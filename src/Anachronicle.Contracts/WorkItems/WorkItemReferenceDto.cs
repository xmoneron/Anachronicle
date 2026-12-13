namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Lightweight reference to a parent or sub-work-item record.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="Title">The descriptive title of the referenced work item.</param>
/// <param name="Status">The current lifecycle status of the referenced work item.</param>
public sealed record WorkItemReferenceDto(
    string WorkItemId,
    string Title,
    WorkItemStatus Status);
