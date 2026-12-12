namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;

/// <summary>
/// Result returned after updating a task's living context summary.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="ContextLength">The character length of the newly saved context summary.</param>
/// <param name="PreviousUpdatedAtUtc">Timestamp (UTC) of the task prior to this update.</param>
/// <param name="TaskUpdatedAtUtc">Timestamp (UTC) when the task was updated.</param>
public record UpdateTaskContextResult(
    string TaskId,
    int ContextLength,
    DateTimeOffset PreviousUpdatedAtUtc,
    DateTimeOffset TaskUpdatedAtUtc);
