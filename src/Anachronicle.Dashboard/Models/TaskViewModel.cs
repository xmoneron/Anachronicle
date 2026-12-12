namespace Anachronicle.Dashboard.Models;

/// <summary>
/// View model representing an active task displayed on the dashboard.
/// </summary>
/// <param name="TaskId">The readable task identifier (e.g. TSK-1).</param>
/// <param name="Title">The descriptive title of the task.</param>
/// <param name="Objective">The definition of done or primary objective.</param>
/// <param name="Type">The task classification type (Development, Analysis, General).</param>
/// <param name="Status">The lifecycle status (Open, InProgress, Paused, Blocked).</param>
/// <param name="ContextSummary">Optional raw context or investigation notes.</param>
/// <param name="ParentTaskId">Optional readable identifier of the parent task.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the task was created.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the task was last updated.</param>
/// <param name="Todos">The checklist items associated with this task.</param>
public record TaskViewModel(
    string TaskId,
    string Title,
    string Objective,
    string Type,
    string Status,
    string? ContextSummary,
    string? ParentTaskId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<TodoItemViewModel> Todos)
{
    /// <summary>
    /// Gets the number of completed checklist items.
    /// </summary>
    public int CompletedTodosCount => Todos.Count(t => t.IsCompleted);

    /// <summary>
    /// Gets the total number of checklist items.
    /// </summary>
    public int TotalTodosCount => Todos.Count;

    /// <summary>
    /// Gets the overall checklist completion percentage (from 0 to 100).
    /// </summary>
    public int ProgressPercentage => TotalTodosCount == 0
        ? 0
        : (int)Math.Round((double)CompletedTodosCount / TotalTodosCount * 100);
}

/// <summary>
/// View model representing an actionable checklist item associated with a task.
/// </summary>
/// <param name="Id">The unique identifier of the checklist item.</param>
/// <param name="OrderIndex">The zero-based sequential display order index.</param>
/// <param name="Description">The description of the checklist action.</param>
/// <param name="IsCompleted">Indicates whether the action has been completed.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the checklist item was created.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the checklist item was completed, if applicable.</param>
public record TodoItemViewModel(
    int Id,
    int OrderIndex,
    string Description,
    bool IsCompleted,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? CompletedAtUtc
);
