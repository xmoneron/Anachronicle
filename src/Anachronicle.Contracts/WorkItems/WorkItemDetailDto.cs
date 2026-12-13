namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Data transfer object representing the full read-only detail of a work item.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="Title">The descriptive title of the work item.</param>
/// <param name="Objective">The definition of done or primary objective.</param>
/// <param name="Type">The work item classification type.</param>
/// <param name="Status">The current lifecycle status of the work item.</param>
/// <param name="ContextSummary">Optional raw Markdown context or investigation notes.</param>
/// <param name="ParentWorkItem">Optional lightweight reference to the parent work item.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the work item was created.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the work item was last updated.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the work item was completed, if applicable.</param>
/// <param name="Todos">The ordered collection of checklist items associated with the work item.</param>
/// <param name="SubWorkItems">The collection of lightweight sub-work-item references.</param>
/// <param name="NotesCount">The total number of activity journal notes associated with the work item.</param>
public sealed record WorkItemDetailDto(
    string WorkItemId,
    string Title,
    string Objective,
    WorkItemType Type,
    WorkItemStatus Status,
    string? ContextSummary,
    WorkItemReferenceDto? ParentWorkItem,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    IReadOnlyList<TodoItemDto> Todos,
    IReadOnlyList<WorkItemReferenceDto> SubWorkItems,
    int NotesCount);
