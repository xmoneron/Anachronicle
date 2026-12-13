namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;

/// <summary>
/// Result returned after updating a work item's living context summary.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="ContextLength">The character length of the persisted context summary.</param>
/// <param name="PreviousUpdatedAtUtc">The previous UTC update timestamp before this change.</param>
/// <param name="WorkItemUpdatedAtUtc">The new UTC update timestamp after this change.</param>
public record UpdateWorkItemContextResult(
    string WorkItemId,
    int ContextLength,
    DateTimeOffset PreviousUpdatedAtUtc,
    DateTimeOffset WorkItemUpdatedAtUtc);
