using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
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
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<TaskInitializeCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskInitializeCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context for persistence.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public TaskInitializeCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<TaskInitializeCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Handles the task initialization command by persisting the task record and its checklist items.
    /// </summary>
    /// <param name="command">The command containing task initialization data.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A successful result containing the initialized task details, or a failure if validation or parent lookup fails.</returns>
    public async ValueTask<Result<TaskInitializeResult>> Handle(
        TaskInitializeCommand command,
        CancellationToken cancellationToken)
    {
        if (!TaskInitializeCommandValidator.TryParseType(command.Type, out var taskType))
        {
            return Error.Validation("Task.InvalidType", $"Invalid task type '{command.Type}'.");
        }

        int? parentId = null;
        if (!string.IsNullOrWhiteSpace(command.ParentTaskId))
        {
            if (!TaskIdParser.TryParse(command.ParentTaskId, out var parsedId))
            {
                return Error.Validation("Task.InvalidParentId", $"Invalid parent task identifier format '{command.ParentTaskId}'.");
            }

            var parentExists = await _dbContext.Tasks.AnyAsync(t => t.Id == parsedId, cancellationToken);
            if (!parentExists)
            {
                _logger.TaskNotFound(command.ParentTaskId);
                return Error.NotFound("Task.ParentNotFound", $"Parent task '{command.ParentTaskId}' does not exist.");
            }

            parentId = parsedId;
        }

        var now = _timeProvider.GetUtcNow();
        var task = new TaskRecord
        {
            Title = command.Title.Trim(),
            Objective = command.Objective.Trim(),
            Type = taskType,
            Status = TaskRecordStatus.Open,
            ContextSummary = string.IsNullOrWhiteSpace(command.Context) ? null : command.Context.Trim(),
            ParentTaskId = parentId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Todos = command.InitialTodos?
                .Where(todo => !string.IsNullOrWhiteSpace(todo))
                .Select(todo => new TodoItem
                {
                    Description = todo.Trim(),
                    IsCompleted = false,
                    CreatedAtUtc = now
                })
                .ToList() ?? []
        };

        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _publisher.Publish(new TaskCreatedEvent(task.ToResponseDto(), now), cancellationToken);
        _logger.TaskInitialized(task.TaskId, task.Type.ToString(), task.Todos.Count);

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
