using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;

/// <summary>
/// Command to replace the living Markdown context summary of a task, with optional timing-conflict detection.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="ContextSummary">The new Markdown context summary.</param>
/// <param name="ExpectedUpdatedAtUtc">Optional ISO-8601 UTC timestamp from the last read to detect concurrent updates.</param>
public record UpdateTaskContextCommand(
    string TaskId,
    string ContextSummary,
    DateTimeOffset? ExpectedUpdatedAtUtc = null)
    : ICommand<Result<UpdateTaskContextResult>>;
