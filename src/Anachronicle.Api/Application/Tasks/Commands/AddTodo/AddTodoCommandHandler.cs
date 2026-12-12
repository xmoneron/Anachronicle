using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTodo;

/// <summary>
/// Handles <see cref="AddTodoCommand"/> by appending a todo item and broadcasting a task update.
/// </summary>
public class AddTodoCommandHandler : ICommandHandler<AddTodoCommand, Result<AddTodoResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<AddTodoCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AddTodoCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public AddTodoCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<AddTodoCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the add todo command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the created todo result or failure details.</returns>
    public async ValueTask<Result<AddTodoResult>> Handle(
        AddTodoCommand command,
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

        var now = _timeProvider.GetUtcNow();
        var nextOrder = task.Todos.Count == 0 ? 0 : task.Todos.Max(t => t.OrderIndex) + 1;
        var todo = new TodoItem
        {
            Description = command.Description.Trim(),
            OrderIndex = nextOrder,
            IsCompleted = false,
            CreatedAtUtc = now
        };

        task.Todos.Add(todo);
        task.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new TaskUpdatedEvent(task.ToResponseDto(), now), cancellationToken);
        _logger.TodoAdded(todo.Id, task.TaskId, todo.OrderIndex);

        return new AddTodoResult(
            task.TaskId,
            todo.Id,
            todo.OrderIndex,
            todo.Description,
            task.UpdatedAtUtc);
    }
}
