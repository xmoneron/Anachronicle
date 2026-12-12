namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents a chronological progress note or decision entry attached to a task.
/// </summary>
public class TaskNote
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
    /// Gets or sets the raw Markdown content of the note.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the author name for this note (defaults to <c>"Agent"</c>).
    /// </summary>
    public string Author { get; set; } = "Agent";

    /// <summary>
    /// Gets or sets the timestamp (UTC) when this note was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
