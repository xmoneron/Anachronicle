namespace Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;

/// <summary>
/// Lightweight data transfer object representing a non-completed work item summary for MCP discovery.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="Title">The descriptive title of the work item.</param>
/// <param name="Type">The work item classification type (Development, Analysis, General).</param>
/// <param name="Status">The current lifecycle status (Open, InProgress, Paused, Blocked).</param>
/// <param name="CompletedTodosCount">The number of completed checklist items.</param>
/// <param name="TotalTodosCount">The total number of checklist items.</param>
/// <param name="ParentWorkItemId">Optional readable identifier of the parent work item.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the work item was last updated.</param>
public record ActiveWorkItemSummaryDto(
    string WorkItemId,
    string Title,
    string Type,
    string Status,
    int CompletedTodosCount,
    int TotalTodosCount,
    string? ParentWorkItemId,
    DateTimeOffset UpdatedAtUtc
);
