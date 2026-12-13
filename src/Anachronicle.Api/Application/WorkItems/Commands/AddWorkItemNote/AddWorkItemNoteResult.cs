namespace Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;

/// <summary>
/// Result returned after appending a progress note to a work item.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="NoteId">The unique identifier assigned to the created note.</param>
/// <param name="Author">The effective author recorded for the note.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the note was created.</param>
/// <param name="WorkItemUpdatedAtUtc">Timestamp (UTC) when the parent work item was last updated.</param>
public record AddWorkItemNoteResult(
    string WorkItemId,
    int NoteId,
    string Author,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset WorkItemUpdatedAtUtc);
