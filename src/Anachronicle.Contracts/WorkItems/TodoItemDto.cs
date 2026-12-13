namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Data transfer object representing an actionable checklist item associated with a work item.
/// </summary>
/// <param name="Id">The unique identifier of the checklist item.</param>
/// <param name="Description">The description of the checklist action.</param>
/// <param name="IsCompleted">Indicates whether the action has been completed.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the checklist item was created.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the checklist item was completed, if applicable.</param>
public sealed record TodoItemDto(
    int Id,
    string Description,
    bool IsCompleted,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? CompletedAtUtc);
