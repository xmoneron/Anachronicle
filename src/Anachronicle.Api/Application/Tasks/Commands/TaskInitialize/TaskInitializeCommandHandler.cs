using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;

/// <summary>
/// Handles the execution of <see cref="TaskInitializeCommand"/> to persist a new task and its initial checklist.
/// </summary>
public class TaskInitializeCommandHandler : ICommandHandler<TaskInitializeCommand, Result<TaskInitializeResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskInitializeCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context for persistence.</param>
    /// <param name="mediator">The mediator instance for publishing domain events.</param>
    public TaskInitializeCommandHandler(AnachronicleDbContext dbContext, IMediator mediator)
    {
        _dbContext = dbContext;
        _mediator = mediator;
    }

    /// <summary>
    /// Handles the task initialization command by persisting the task record and its checklist items.
    /// </summary>
    /// <param name="command">The command containing task initialization data.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A successful result containing the initialized task details, or a not found error if the parent task does not exist.</returns>
    public async ValueTask<Result<TaskInitializeResult>> Handle(
        TaskInitializeCommand command,
        CancellationToken cancellationToken)
    {
        int? parentId = null;
        if (!string.IsNullOrWhiteSpace(command.ParentTaskId))
        {
            TaskIdParser.TryParse(command.ParentTaskId, out var parsedId);
            var parentExists = await _dbContext.Tasks.AnyAsync(t => t.Id == parsedId, cancellationToken);
            if (!parentExists)
            {
                return Error.NotFound("Task.ParentNotFound", $"Parent task '{command.ParentTaskId}' does not exist.");
            }

            parentId = parsedId;
        }

        var taskType = string.IsNullOrWhiteSpace(command.Type)
            ? TaskRecordType.Development
            : Enum.Parse<TaskRecordType>(command.Type.Trim(), ignoreCase: true);

        var now = DateTimeOffset.UtcNow;
        var task = new TaskRecord
        {
            Title = command.Title.Trim(),
            Objective = command.Objective.Trim(),
            Type = taskType,
            Status = TaskRecordStatus.Open,
            ContextSummary = string.IsNullOrWhiteSpace(command.Context) ? null : command.Context.Trim(),
            ParentTaskId = parentId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        if (command.InitialTodos != null && command.InitialTodos.Count > 0)
        {
            var order = 0;
            foreach (var todo in command.InitialTodos)
            {
                if (string.IsNullOrWhiteSpace(todo))
                {
                    continue;
                }

                task.Todos.Add(new TodoItem
                {
                    Description = todo.Trim(),
                    OrderIndex = order++,
                    IsCompleted = false,
                    CreatedAtUtc = now
                });
            }
        }

        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var responseDto = new TaskResponseDto(
            TaskId: task.TaskId,
            Title: task.Title,
            Objective: task.Objective,
            Type: task.Type.ToString(),
            Status: task.Status.ToString(),
            ContextSummary: task.ContextSummary,
            ParentTaskId: task.ParentTaskId.HasValue ? $"TSK-{task.ParentTaskId.Value}" : null,
            CreatedAtUtc: task.CreatedAtUtc,
            UpdatedAtUtc: task.UpdatedAtUtc,
            Todos: task.Todos
                .OrderBy(t => t.OrderIndex)
                .Select(t => new TodoItemResponseDto(
                    Id: t.Id,
                    OrderIndex: t.OrderIndex,
                    Description: t.Description,
                    IsCompleted: t.IsCompleted,
                    CreatedAtUtc: t.CreatedAtUtc,
                    CompletedAtUtc: t.CompletedAtUtc
                ))
                .ToList()
        );

        await _mediator.Publish(new TaskCreatedEvent(responseDto, now), cancellationToken);

        return new TaskInitializeResult(
            TaskId: task.TaskId,
            Title: task.Title,
            Type: task.Type.ToString(),
            Status: task.Status.ToString(),
            TodoCount: task.Todos.Count,
            CreatedAtUtc: task.CreatedAtUtc,
            Message: $"Task {task.TaskId} successfully initialized with {task.Todos.Count} todos."
        );
    }
}
