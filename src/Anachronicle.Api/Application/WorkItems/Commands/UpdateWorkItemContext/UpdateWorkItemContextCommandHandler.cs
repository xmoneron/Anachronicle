using System.Globalization;
using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;

/// <summary>
/// Handles <see cref="UpdateWorkItemContextCommand"/> by updating the work item context summary and broadcasting an update.
/// </summary>
public class UpdateWorkItemContextCommandHandler
    : ICommandHandler<UpdateWorkItemContextCommand, Result<UpdateWorkItemContextResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<UpdateWorkItemContextCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWorkItemContextCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateWorkItemContextCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<UpdateWorkItemContextCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the work item context summary update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the context update result or failure details.</returns>
    public async ValueTask<Result<UpdateWorkItemContextResult>> Handle(
        UpdateWorkItemContextCommand command,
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

        // Optimistic concurrency guard: reject the overwrite if another agent updated the work item since the caller's last read.
        if (command.LastKnownUpdatedAtUtc.HasValue &&
            !MatchesMicrosecondPrecision(command.LastKnownUpdatedAtUtc.Value, workItem.UpdatedAtUtc))
        {
            return Error.Conflict(
                "WorkItem.ConcurrencyConflict",
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Work item '{workItem.WorkItemId}' was modified at {workItem.UpdatedAtUtc.UtcDateTime:O} (caller last saw {command.LastKnownUpdatedAtUtc.Value.UtcDateTime:O}). Refresh with work_item_get before updating."));
        }

        var previousUpdatedAtUtc = workItem.UpdatedAtUtc;
        var now = _timeProvider.GetUtcNow();

        workItem.ContextSummary = command.ContextSummary.Trim();
        workItem.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new WorkItemUpdatedEvent(workItem.ToWorkItemDto(), now), cancellationToken);
        _logger.WorkItemContextUpdated(workItem.WorkItemId, workItem.ContextSummary.Length);

        return new UpdateWorkItemContextResult(
            workItem.WorkItemId,
            workItem.ContextSummary.Length,
            previousUpdatedAtUtc,
            workItem.UpdatedAtUtc);
    }

    private static bool MatchesMicrosecondPrecision(DateTimeOffset expected, DateTimeOffset actual) =>
        expected.UtcTicks / TimeSpan.TicksPerMicrosecond == actual.UtcTicks / TimeSpan.TicksPerMicrosecond;
}
