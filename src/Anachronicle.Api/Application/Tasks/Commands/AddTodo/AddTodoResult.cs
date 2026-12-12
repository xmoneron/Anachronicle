namespace Anachronicle.Api.Application.Tasks.Commands.AddTodo;

/// <summary>
/// Result returned after appending a new todo item to a task.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="TodoId">The unique identifier assigned to the new todo item.</param>
/// <param name="OrderIndex">The sequential order index of the new todo item.</param>
/// <param name="Description">The description of the new todo item.</param>
/// <param name="TaskUpdatedAtUtc">Timestamp (UTC) when the parent task was last updated.</param>
public record AddTodoResult(
    string TaskId,
    int TodoId,
    int OrderIndex,
    string Description,
    DateTimeOffset TaskUpdatedAtUtc);
