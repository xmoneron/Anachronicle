using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;

/// <summary>
/// Handles the execution of <see cref="GetActiveWorkItemsSummaryQuery"/> to retrieve lightweight active work item summaries.
/// </summary>
public class GetActiveWorkItemsSummaryQueryHandler
    : IQueryHandler<GetActiveWorkItemsSummaryQuery, Result<IReadOnlyList<ActiveWorkItemSummaryDto>>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetActiveWorkItemsSummaryQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetActiveWorkItemsSummaryQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query work item records.</param>
    /// <param name="logger">The logger instance.</param>
    public GetActiveWorkItemsSummaryQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetActiveWorkItemsSummaryQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the retrieval of lightweight summaries for all non-completed work items, ordered by most recently updated first.
    /// </summary>
    /// <param name="query">The query object.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the list of active work item summaries.</returns>
    public async ValueTask<Result<IReadOnlyList<ActiveWorkItemSummaryDto>>> Handle(
        GetActiveWorkItemsSummaryQuery query,
        CancellationToken cancellationToken)
    {
        var projected = await _dbContext.WorkItems
            .AsNoTracking()
            .Where(w => w.Status != WorkItemStatus.Completed)
            .OrderByDescending(w => w.UpdatedAtUtc)
            .Select(w => new
            {
                w.Id,
                w.Title,
                w.Type,
                w.Status,
                CompletedTodosCount = w.Todos.Count(td => td.IsCompleted),
                TotalTodosCount = w.Todos.Count(),
                w.ParentWorkItemId,
                w.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var dtos = projected
            .Select(w => new ActiveWorkItemSummaryDto(
                WorkItemId: $"WRK-{w.Id}",
                Title: w.Title,
                Type: w.Type.ToString(),
                Status: w.Status.ToString(),
                CompletedTodosCount: w.CompletedTodosCount,
                TotalTodosCount: w.TotalTodosCount,
                ParentWorkItemId: w.ParentWorkItemId.HasValue ? $"WRK-{w.ParentWorkItemId.Value}" : null,
                UpdatedAtUtc: w.UpdatedAtUtc))
            .ToList();

        _logger.ActiveWorkItemSummariesRetrieved(dtos.Count);

        return Result<IReadOnlyList<ActiveWorkItemSummaryDto>>.Success(dtos);
    }
}
