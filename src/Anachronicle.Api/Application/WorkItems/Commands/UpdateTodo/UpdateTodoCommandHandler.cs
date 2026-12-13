using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;

/// <summary>
/// Handles <see cref="UpdateTodoCommand"/> by updating the target todo item and broadcasting a work item update.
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
        if (!WorkItemIdParser.TryParse(command.WorkItemId, out var numericId))
        {
            return Error.Validation("WorkItem.InvalidId", $"Invalid work item identifier format '{command.WorkItemId}'.");
        }

        var workItem = await _dbContext.WorkItems
            .Include(w => w.Todos)
            .FirstOrDefaultAsync(w => w.Id == numericId, cancellationToken);

        if (workItem is null)
        {
            _logger.WorkItemNotFound(command.WorkItemId);
            return Error.NotFound("WorkItem.NotFound", $"Work item '{command.WorkItemId}' was not found.");
        }

        var todo = workItem.Todos.FirstOrDefault(t => t.Id == command.TodoId);
        if (todo is null)
        {
            return Error.NotFound("Todo.NotFound", $"Todo '{command.TodoId}' was not found on work item '{workItem.WorkItemId}'.");
        }

        var now = _timeProvider.GetUtcNow();
        todo.IsCompleted = command.IsCompleted;
        todo.CompletedAtUtc = command.IsCompleted ? todo.CompletedAtUtc ?? now : null;
        workItem.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new WorkItemUpdatedEvent(workItem.ToWorkItemDto(), now), cancellationToken);
        _logger.TodoUpdated(todo.Id, workItem.WorkItemId, todo.IsCompleted);

        return new UpdateTodoResult(
            workItem.WorkItemId,
            todo.Id,
            todo.Description,
            todo.IsCompleted,
            todo.CompletedAtUtc,
            workItem.UpdatedAtUtc);
    }
}
