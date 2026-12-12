using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;

/// <summary>
/// Handles <see cref="UpdateTodoCommand"/> by updating the target todo item and broadcasting a task update.
/// </summary>
public class UpdateTodoCommandHandler : ICommandHandler<UpdateTodoCommand, Result<UpdateTodoResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<UpdateTodoCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTodoCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateTodoCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<UpdateTodoCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the todo completion update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the update result or failure details.</returns>
    public async ValueTask<Result<UpdateTodoResult>> Handle(
        UpdateTodoCommand command,
        CancellationToken cancellationToken)
    {
        if (!TaskIdParser.TryParse(command.TaskId, out var numericId))
        {
            return Error.Validation("Task.InvalidId", $"Invalid task identifier format '{command.TaskId}'.");
        }

        var task = await _dbContext.Tasks
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Id == numericId, cancellationToken);

        if (task is null)
        {
            _logger.TaskNotFound(command.TaskId);
            return Error.NotFound("Task.NotFound", $"Task '{command.TaskId}' was not found.");
        }

        var todo = task.Todos.FirstOrDefault(t => t.Id == command.TodoId);
        if (todo is null)
        {
            return Error.NotFound("Todo.NotFound", $"Todo '{command.TodoId}' was not found on task '{task.TaskId}'.");
        }

        var now = _timeProvider.GetUtcNow();
        todo.IsCompleted = command.IsCompleted;
        todo.CompletedAtUtc = command.IsCompleted ? todo.CompletedAtUtc ?? now : null;
        task.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new TaskUpdatedEvent(task.ToResponseDto(), now), cancellationToken);
        _logger.TodoUpdated(todo.Id, task.TaskId, todo.IsCompleted);

        return new UpdateTodoResult(
            task.TaskId,
            todo.Id,
            todo.Description,
            todo.IsCompleted,
            todo.CompletedAtUtc,
            task.UpdatedAtUtc);
    }
}
