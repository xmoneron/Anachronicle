using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Commands.AddTodo;

/// <summary>
/// Handles <see cref="AddTodoCommand"/> by appending a todo item and broadcasting a work item update.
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

        var now = _timeProvider.GetUtcNow();
        var todo = new TodoItem
        {
            Description = command.Description.Trim(),
            IsCompleted = false,
            CreatedAtUtc = now
        };

        workItem.Todos.Add(todo);
        workItem.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new WorkItemUpdatedEvent(workItem.ToWorkItemDto(), now), cancellationToken);
        _logger.TodoAdded(todo.Id, workItem.WorkItemId);

        return new AddTodoResult(
            workItem.WorkItemId,
            todo.Id,
            todo.Description,
            workItem.UpdatedAtUtc);
    }
}
