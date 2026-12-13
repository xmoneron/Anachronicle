namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;

/// <summary>
/// Result returned after updating a todo item's completion state.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="TodoId">The unique identifier of the updated todo item.</param>
/// <param name="Description">The description of the todo item.</param>
/// <param name="IsCompleted">The updated completion state.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the todo was completed, or <see langword="null"/> if pending.</param>
/// <param name="WorkItemUpdatedAtUtc">Timestamp (UTC) when the parent work item was last updated.</param>
public record UpdateTodoResult(
    string WorkItemId,
    int TodoId,
    string Description,
    bool IsCompleted,
    DateTimeOffset? CompletedAtUtc,
    DateTimeOffset WorkItemUpdatedAtUtc);
