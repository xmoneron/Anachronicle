namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents a primary unit of work or tracking item within the Anachronicle context engine.
/// </summary>
public class TaskRecord
{
    /// <summary>
    /// Gets or sets the internal database primary key identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets the human-friendly identifier formatted as TSK-{Id}.
    /// </summary>
    public string TaskId => $"TSK-{Id}";

    /// <summary>
    /// Gets or sets the descriptive title of the task.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the primary objective or Definition of Done for this task.
    /// </summary>
    public string Objective { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the task classification type.
    /// </summary>
    public TaskRecordType Type { get; set; } = TaskRecordType.Development;

    /// <summary>
    /// Gets or sets the current lifecycle status of the task.
    /// </summary>
    public TaskRecordStatus Status { get; set; } = TaskRecordStatus.Open;

    /// <summary>
    /// Gets or sets the raw markdown context, investigation notes, or file references.
    /// </summary>
    public string? ContextSummary { get; set; }

    /// <summary>
    /// Gets or sets the optional foreign key identifier of a parent task.
    /// </summary>
    public int? ParentTaskId { get; set; }

    /// <summary>
    /// Gets or sets the optional parent task record navigation property.
    /// </summary>
    public TaskRecord? ParentTask { get; set; }

    /// <summary>
    /// Gets or sets the sub-tasks branched from or belonging to this task.
    /// </summary>
    public List<TaskRecord> SubTasks { get; set; } = [];

    /// <summary>
    /// Gets or sets the timestamp (UTC) when the task was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the timestamp (UTC) when the task was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the timestamp (UTC) when the task was completed, if applicable.
    /// </summary>
    public DateTimeOffset? CompletedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the collection of checklist items associated with this task.
    /// </summary>
    public List<TodoItem> Todos { get; set; } = [];

    /// <summary>
    /// Gets or sets the collection of chronological activity notes associated with this task.
    /// </summary>
    public List<TaskNote> Notes { get; set; } = [];
}
