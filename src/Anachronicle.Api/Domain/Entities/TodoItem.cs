namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents an actionable checklist item associated with a specific work item.
/// </summary>
public class TodoItem
{
    /// <summary>
    /// Gets or sets the primary key identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the foreign key identifier of the parent work item.
    /// </summary>
    public int WorkItemId { get; set; }

    /// <summary>
    /// Gets or sets the parent work item navigation property.
    /// </summary>
    public WorkItem? WorkItem { get; set; }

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
