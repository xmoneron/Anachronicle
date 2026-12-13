using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Contracts.WorkItems;
using Mediator;
using Microsoft.EntityFrameworkCore;
using DomainWorkItemStatus = Anachronicle.Api.Domain.Entities.WorkItemStatus;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItems;

/// <summary>
/// Handles the execution of <see cref="GetActiveWorkItemsQuery"/> to retrieve active work items and their checklist items.
/// </summary>
public class GetActiveWorkItemsQueryHandler : IQueryHandler<GetActiveWorkItemsQuery, Result<IReadOnlyList<WorkItemDto>>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetActiveWorkItemsQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetActiveWorkItemsQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query work item records.</param>
    /// <param name="logger">The logger instance.</param>
    public GetActiveWorkItemsQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetActiveWorkItemsQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the retrieval of active work items, filtering out completed items by default and ordering them antichronologically.
    /// </summary>
    /// <param name="query">The query object.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A successful result containing the list of work item DTOs.</returns>
    public async ValueTask<Result<IReadOnlyList<WorkItemDto>>> Handle(
        GetActiveWorkItemsQuery query,
        CancellationToken cancellationToken)
    {
        var workItemsQuery = _dbContext.WorkItems
            .AsNoTracking()
            .Include(w => w.Todos)
            .AsQueryable();

        if (!query.IncludeCompleted)
        {
            workItemsQuery = workItemsQuery.Where(w => w.Status != DomainWorkItemStatus.Completed);
        }

        var workItems = await workItemsQuery
            .OrderByDescending(w => w.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = workItems.Select(w => w.ToWorkItemDto()).ToList();

        _logger.ActiveWorkItemsRetrieved(dtos.Count);

        return Result<IReadOnlyList<WorkItemDto>>.Success(dtos);
    }
}
