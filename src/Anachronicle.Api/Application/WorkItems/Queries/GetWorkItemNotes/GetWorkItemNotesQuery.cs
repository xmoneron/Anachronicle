using Anachronicle.Api.Common.Results;
using Anachronicle.Contracts.WorkItems;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;

/// <summary>
/// Query to retrieve paginated chronological activity journal notes for a work item.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
/// <param name="Limit">Optional maximum number of most recent notes to return.</param>
/// <param name="Offset">Optional number of most recent notes to skip for pagination.</param>
public record GetWorkItemNotesQuery(string WorkItemId, int? Limit = null, int? Offset = null)
    : IQuery<Result<WorkItemNotesDto>>;
