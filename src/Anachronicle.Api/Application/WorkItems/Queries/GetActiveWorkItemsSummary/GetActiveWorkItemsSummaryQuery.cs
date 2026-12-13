using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;

/// <summary>
/// Query to retrieve lightweight summaries for all non-completed work items.
/// </summary>
public record GetActiveWorkItemsSummaryQuery : IQuery<Result<IReadOnlyList<ActiveWorkItemSummaryDto>>>;
