namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;

/// <summary>
/// Result returned after transitioning a work item's lifecycle status.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="PreviousStatus">The status prior to the transition.</param>
/// <param name="Status">The new active status.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the work item was completed, or <see langword="null"/> if not completed.</param>
/// <param name="WorkItemUpdatedAtUtc">Timestamp (UTC) when the work item was last updated.</param>
public record UpdateWorkItemStatusResult(
    string WorkItemId,
    string PreviousStatus,
    string Status,
    DateTimeOffset? CompletedAtUtc,
    DateTimeOffset WorkItemUpdatedAtUtc);
