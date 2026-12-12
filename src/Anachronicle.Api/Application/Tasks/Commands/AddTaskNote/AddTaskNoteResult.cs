namespace Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;

/// <summary>
/// Result returned after appending a progress note to a task.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="NoteId">The unique identifier assigned to the created note.</param>
/// <param name="Author">The effective author recorded for the note.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the note was created.</param>
/// <param name="TaskUpdatedAtUtc">Timestamp (UTC) when the parent task was last updated.</param>
public record AddTaskNoteResult(
    string TaskId,
    int NoteId,
    string Author,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset TaskUpdatedAtUtc);
