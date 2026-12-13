using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;

/// <summary>
/// Handles <see cref="UpdateWorkItemStatusCommand"/> by updating the work item lifecycle status and broadcasting an update.
/// </summary>
public class UpdateWorkItemStatusCommandHandler
    : ICommandHandler<UpdateWorkItemStatusCommand, Result<UpdateWorkItemStatusResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<UpdateWorkItemStatusCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWorkItemStatusCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateWorkItemStatusCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<UpdateWorkItemStatusCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the work item status update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the status update result or failure details.</returns>
    public async ValueTask<Result<UpdateWorkItemStatusResult>> Handle(
        UpdateWorkItemStatusCommand command,
        CancellationToken cancellationToken)
    {
        if (!UpdateWorkItemStatusCommandValidator.TryParseStatus(command.Status, out var targetStatus))
        {
            return Error.Validation("WorkItem.InvalidStatus", $"Invalid work item status '{command.Status}'.");
        }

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

        var previousStatus = workItem.Status.ToString();
        var now = _timeProvider.GetUtcNow();

        workItem.Status = targetStatus;
        workItem.CompletedAtUtc = targetStatus == WorkItemStatus.Completed ? workItem.CompletedAtUtc ?? now : null;
        workItem.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new WorkItemUpdatedEvent(workItem.ToWorkItemDto(), now), cancellationToken);
        _logger.WorkItemStatusUpdated(workItem.WorkItemId, previousStatus, targetStatus.ToString());

        return new UpdateWorkItemStatusResult(
            workItem.WorkItemId,
            previousStatus,
            targetStatus.ToString(),
            workItem.CompletedAtUtc,
            workItem.UpdatedAtUtc);
    }
}
