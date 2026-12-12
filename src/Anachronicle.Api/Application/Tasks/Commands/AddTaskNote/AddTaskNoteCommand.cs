using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;

/// <summary>
/// Command to append a chronological progress note to a task activity journal.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="Content">The raw Markdown or plain-text content of the note.</param>
/// <param name="Author">Optional author name (defaults to <c>"Agent"</c> when omitted).</param>
public record AddTaskNoteCommand(string TaskId, string Content, string? Author = null)
    : ICommand<Result<AddTaskNoteResult>>;
