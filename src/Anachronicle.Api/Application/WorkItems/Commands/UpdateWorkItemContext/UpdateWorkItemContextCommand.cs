using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;

/// <summary>
/// Command to update the living Markdown context summary of a work item, with optional optimistic concurrency checking.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
/// <param name="ContextSummary">The new Markdown context summary replacing the previous summary.</param>
/// <param name="LastKnownUpdatedAtUtc">
/// Optional ISO-8601 UTC timestamp last observed by the caller; when provided, rejects the update if the work item was modified since then.
/// </param>
public record UpdateWorkItemContextCommand(
    string WorkItemId,
    string ContextSummary,
    DateTimeOffset? LastKnownUpdatedAtUtc = null)
    : ICommand<Result<UpdateWorkItemContextResult>>;
