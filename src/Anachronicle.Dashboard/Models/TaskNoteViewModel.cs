namespace Anachronicle.Dashboard.Models;

/// <summary>
/// View model representing a single chronological progress note in the dashboard task detail modal.
/// </summary>
/// <param name="Id">The unique database identifier of the note.</param>
/// <param name="Content">The raw Markdown or plain-text content of the note.</param>
/// <param name="Author">The author who recorded the note.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the note was created.</param>
public record TaskNoteViewModel(
    int Id,
    string Content,
    string Author,
    DateTimeOffset CreatedAtUtc
);
