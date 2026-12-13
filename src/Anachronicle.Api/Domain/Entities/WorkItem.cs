namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents a primary unit of work or tracking item within the Anachronicle context engine.
/// </summary>
public class WorkItem
{
    /// <summary>
    /// Gets or sets the internal database primary key identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets the human-friendly identifier formatted as WRK-{Id}.
    /// </summary>
    public string WorkItemId => $"WRK-{Id}";

    /// <summary>
    /// Gets or sets the descriptive title of the work item.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the primary objective or Definition of Done for this work item.
    /// </summary>
    public string Objective { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the work item classification type.
    /// </summary>
    public WorkItemType Type { get; set; } = WorkItemType.Development;

    /// <summary>
    /// Gets or sets the current lifecycle status of the work item.
    /// </summary>
    public WorkItemStatus Status { get; set; } = WorkItemStatus.Open;

    /// <summary>
    /// Gets or sets the raw markdown context, investigation notes, or file references.
    /// </summary>
    public string? ContextSummary { get; set; }

    /// <summary>
    /// Gets or sets the optional foreign key identifier of a parent work item.
    /// </summary>
    public int? ParentWorkItemId { get; set; }

    /// <summary>
    /// Gets or sets the optional parent work item navigation property.
    /// </summary>
    public WorkItem? ParentWorkItem { get; set; }

    /// <summary>
    /// Gets or sets the sub-work-items branched from or belonging to this work item.
    /// </summary>
    public List<WorkItem> SubWorkItems { get; set; } = [];

    /// <summary>
    /// Gets or sets the timestamp (UTC) when the work item was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the timestamp (UTC) when the work item was last updated.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the timestamp (UTC) when the work item was completed, if applicable.
    /// </summary>
    public DateTimeOffset? CompletedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the collection of checklist items associated with this work item.
    /// </summary>
    public List<TodoItem> Todos { get; set; } = [];

    /// <summary>
    /// Gets or sets the collection of chronological activity notes associated with this work item.
    /// </summary>
    public List<WorkItemNote> Notes { get; set; } = [];
}
