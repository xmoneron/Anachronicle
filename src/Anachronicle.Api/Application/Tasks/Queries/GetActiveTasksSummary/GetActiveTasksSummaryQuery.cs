using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;

/// <summary>
/// Query to retrieve lightweight summaries of all non-completed tasks.
/// </summary>
public record GetActiveTasksSummaryQuery() : IQuery<Result<IReadOnlyList<ActiveTaskSummaryDto>>>;
