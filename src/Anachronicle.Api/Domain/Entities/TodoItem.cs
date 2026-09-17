namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents an actionable checklist item associated with a specific task.
/// </summary>
public class TodoItem
{
    /// <summary>
    /// Gets or sets the primary key identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the foreign key identifier of the parent task.
    /// </summary>
    public int TaskRecordId { get; set; }

    /// <summary>
    /// Gets or sets the parent task record navigation property.
    /// </summary>
    public TaskRecord? TaskRecord { get; set; }

    /// <summary>
    /// Gets or sets the sequential display and execution order index within the task checklist.
    /// </summary>
    public int OrderIndex { get; set; }

    /// <summary>
    /// Gets or sets the description of the action item.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether this item has been completed.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets the timestamp (UTC) when this item was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the timestamp (UTC) when this item was marked as completed, if applicable.
    /// </summary>
    public DateTimeOffset? CompletedAtUtc { get; set; }
}
