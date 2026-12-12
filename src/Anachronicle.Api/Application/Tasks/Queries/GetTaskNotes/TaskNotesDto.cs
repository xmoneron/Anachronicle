namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;

/// <summary>
/// Data transfer object representing a single chronological progress note attached to a task.
/// </summary>
/// <param name="Id">The unique database identifier of the note.</param>
/// <param name="Content">The raw Markdown or plain-text content of the note.</param>
/// <param name="Author">The author who recorded the note.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the note was created.</param>
public record TaskNoteDto(
    int Id,
    string Content,
    string Author,
    DateTimeOffset CreatedAtUtc);

/// <summary>
/// Data transfer object representing a paginated slice of a task's chronological notes journal.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="TotalCount">The total number of notes belonging to the task.</param>
/// <param name="HasMore">Indicates whether older notes exist beyond the current page.</param>
/// <param name="Notes">The chronological list of notes in the current page.</param>
public record TaskNotesDto(
    string TaskId,
    int TotalCount,
    bool HasMore,
    IReadOnlyList<TaskNoteDto> Notes);
