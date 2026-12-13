using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;

/// <summary>
/// Command to append a chronological progress note to a work item activity journal.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
/// <param name="Content">The raw Markdown or plain-text content of the note.</param>
/// <param name="Author">Optional author name (defaults to <c>"Agent"</c> when omitted).</param>
public record AddWorkItemNoteCommand(string WorkItemId, string Content, string? Author = null)
    : ICommand<Result<AddWorkItemNoteResult>>;
