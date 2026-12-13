using Anachronicle.Api.Common.Results;
using Anachronicle.Contracts.WorkItems;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItems;

/// <summary>
/// Query to retrieve work items and their checklist items (active only by default, or all when <paramref name="IncludeCompleted"/> is <see langword="true"/>).
/// </summary>
/// <param name="IncludeCompleted">When <see langword="true"/>, includes completed work items.</param>
public record GetActiveWorkItemsQuery(bool IncludeCompleted = false) : IQuery<Result<IReadOnlyList<WorkItemDto>>>;
