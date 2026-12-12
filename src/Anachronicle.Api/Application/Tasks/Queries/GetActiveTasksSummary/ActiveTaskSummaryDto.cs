namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;

/// <summary>
/// Lightweight data transfer object representing a non-completed task summary for MCP discovery.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="Title">The descriptive title of the task.</param>
/// <param name="Type">The task classification type (Development, Analysis, General).</param>
/// <param name="Status">The current lifecycle status (Open, InProgress, Paused, Blocked).</param>
/// <param name="CompletedTodosCount">The number of completed checklist items.</param>
/// <param name="TotalTodosCount">The total number of checklist items.</param>
/// <param name="ParentTaskId">Optional readable identifier of the parent task.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the task was last updated.</param>
public record ActiveTaskSummaryDto(
    string TaskId,
    string Title,
    string Type,
    string Status,
    int CompletedTodosCount,
    int TotalTodosCount,
    string? ParentTaskId,
    DateTimeOffset UpdatedAtUtc
);
