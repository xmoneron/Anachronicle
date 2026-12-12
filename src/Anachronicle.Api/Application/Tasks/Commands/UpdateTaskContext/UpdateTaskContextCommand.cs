using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;

/// <summary>
/// Command to replace the living Markdown context summary of a task, with optional optimistic concurrency checking.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="ContextSummary">The new Markdown context summary.</param>
/// <param name="LastKnownUpdatedAtUtc">
/// Optional optimistic concurrency token representing the task's <c>UpdatedAtUtc</c> timestamp last observed by the caller (e.g. from <c>task_get</c>).
/// When provided, the update fails with <c>Task.ConcurrencyConflict</c> if the task was modified by another agent since that timestamp; when <see langword="null"/>, last-write-wins applies.
/// </param>
public record UpdateTaskContextCommand(
    string TaskId,
    string ContextSummary,
    DateTimeOffset? LastKnownUpdatedAtUtc = null)
    : ICommand<Result<UpdateTaskContextResult>>;
