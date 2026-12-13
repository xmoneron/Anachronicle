namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Data transfer object representing a single chronological progress note attached to a work item.
/// </summary>
/// <param name="Id">The unique database identifier of the note.</param>
/// <param name="Content">The raw Markdown or plain-text content of the note.</param>
/// <param name="Author">The author who recorded the note.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the note was created.</param>
public sealed record WorkItemNoteDto(
    int Id,
    string Content,
    string Author,
    DateTimeOffset CreatedAtUtc);

/// <summary>
/// Data transfer object representing a paginated slice of a work item's chronological notes journal.
/// </summary>
/// <param name="WorkItemId">The human-friendly work item identifier (e.g. WRK-1).</param>
/// <param name="TotalCount">The total number of notes belonging to the work item.</param>
/// <param name="HasMore">Indicates whether older notes exist beyond the current page.</param>
/// <param name="Notes">The chronological list of notes in the current page.</param>
public sealed record WorkItemNotesDto(
    string WorkItemId,
    int TotalCount,
    bool HasMore,
    IReadOnlyList<WorkItemNoteDto> Notes);
