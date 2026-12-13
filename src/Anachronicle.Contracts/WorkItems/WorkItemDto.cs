namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Data transfer object representing a work item summary and its checklist items.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="Title">The descriptive title of the work item.</param>
/// <param name="Objective">The definition of done or primary objective.</param>
/// <param name="Type">The work item classification type.</param>
/// <param name="Status">The current lifecycle status of the work item.</param>
/// <param name="ContextSummary">Optional raw context or investigation notes.</param>
/// <param name="ParentWorkItemId">Optional readable identifier of the parent work item.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the work item was created.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the work item was last updated.</param>
/// <param name="Todos">The collection of checklist items associated with the work item.</param>
public sealed record WorkItemDto(
    string WorkItemId,
    string Title,
    string Objective,
    WorkItemType Type,
    WorkItemStatus Status,
    string? ContextSummary,
    string? ParentWorkItemId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<TodoItemDto> Todos);
