namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;

/// <summary>
/// Data transfer object representing a task returned by the active tasks query.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="Title">The descriptive title of the task.</param>
/// <param name="Objective">The definition of done or primary objective.</param>
/// <param name="Type">The task classification type (Development, Analysis, General).</param>
/// <param name="Status">The current status of the task (Open, InProgress, Paused, Blocked).</param>
/// <param name="ContextSummary">Optional raw context or investigation notes.</param>
/// <param name="ParentTaskId">Optional readable identifier of the parent task.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the task was created.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the task was last updated.</param>
/// <param name="Todos">The collection of checklist items associated with the task.</param>
public record TaskResponseDto(
    string TaskId,
    string Title,
    string Objective,
    string Type,
    string Status,
    string? ContextSummary,
    string? ParentTaskId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<TodoItemResponseDto> Todos
);

/// <summary>
/// Data transfer object representing an actionable checklist item associated with a task.
/// </summary>
/// <param name="Id">The unique database identifier of the checklist item.</param>
/// <param name="OrderIndex">The zero-based sequential order index.</param>
/// <param name="Description">The description of the checklist action.</param>
/// <param name="IsCompleted">Indicates whether the action has been completed.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the checklist item was created.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the checklist item was completed, if applicable.</param>
public record TodoItemResponseDto(
    int Id,
    int OrderIndex,
    string Description,
    bool IsCompleted,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? CompletedAtUtc
);
