namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;

/// <summary>
/// Result returned after updating the completion state of a task todo item.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="TodoId">The unique identifier of the updated todo item.</param>
/// <param name="Description">The description of the todo item.</param>
/// <param name="IsCompleted">Indicates whether the todo item is now completed.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the todo item was completed, or <see langword="null"/> if pending.</param>
/// <param name="TaskUpdatedAtUtc">Timestamp (UTC) when the parent task was last updated.</param>
public record UpdateTodoResult(
    string TaskId,
    int TodoId,
    string Description,
    bool IsCompleted,
    DateTimeOffset? CompletedAtUtc,
    DateTimeOffset TaskUpdatedAtUtc);
