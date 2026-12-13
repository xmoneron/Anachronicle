namespace Anachronicle.Api.Application.WorkItems.Commands.AddTodo;

/// <summary>
/// Result returned after appending a new todo item to a work item.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="TodoId">The unique identifier assigned to the new todo item.</param>
/// <param name="Description">The description of the new todo item.</param>
/// <param name="WorkItemUpdatedAtUtc">Timestamp (UTC) when the parent work item was last updated.</param>
public record AddTodoResult(
    string WorkItemId,
    int TodoId,
    string Description,
    DateTimeOffset WorkItemUpdatedAtUtc);
