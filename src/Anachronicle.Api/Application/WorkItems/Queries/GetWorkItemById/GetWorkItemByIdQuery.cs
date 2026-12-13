using Anachronicle.Api.Common.Results;
using Anachronicle.Contracts.WorkItems;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;

/// <summary>
/// Query to retrieve full read-only details, context, checklist items, and relationships of a specific work item.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
public record GetWorkItemByIdQuery(string WorkItemId) : IQuery<Result<WorkItemDetailDto>>;
