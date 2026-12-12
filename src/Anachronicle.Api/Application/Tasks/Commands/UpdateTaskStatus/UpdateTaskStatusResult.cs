namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;

/// <summary>
/// Result returned after transitioning a task to a new lifecycle status.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="PreviousStatus">The task status prior to the update.</param>
/// <param name="Status">The new task status.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the task was completed, or <see langword="null"/> if not completed.</param>
/// <param name="TaskUpdatedAtUtc">Timestamp (UTC) when the task was last updated.</param>
public record UpdateTaskStatusResult(
    string TaskId,
    string PreviousStatus,
    string Status,
    DateTimeOffset? CompletedAtUtc,
    DateTimeOffset TaskUpdatedAtUtc);
