using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Contracts.WorkItems;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;

/// <summary>
/// Handles the execution of <see cref="GetWorkItemByIdQuery"/> to retrieve full read-only work item details.
/// </summary>
public class GetWorkItemByIdQueryHandler : IQueryHandler<GetWorkItemByIdQuery, Result<WorkItemDetailDto>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetWorkItemByIdQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetWorkItemByIdQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query work item records.</param>
    /// <param name="logger">The logger instance.</param>
    public GetWorkItemByIdQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetWorkItemByIdQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the retrieval of full work item details by identifier in read-only mode.
    /// </summary>
    /// <param name="query">The query containing the work item identifier.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the work item detail DTO, or a validation/not-found error.</returns>
    public async ValueTask<Result<WorkItemDetailDto>> Handle(
        GetWorkItemByIdQuery query,
        CancellationToken cancellationToken)
    {
        if (!WorkItemIdParser.TryParse(query.WorkItemId, out var numericId))
        {
            return Error.Validation(
                "Validation.Failed",
                $"Invalid work item identifier format '{query.WorkItemId}'. Expected formats such as 'WRK-1', '#1', or '1'.");
        }

        var projection = await _dbContext.WorkItems
            .AsNoTracking()
            .Where(w => w.Id == numericId)
            .Select(WorkItemDetailProjections.ToProjection)
            .FirstOrDefaultAsync(cancellationToken);

        if (projection is null)
        {
            _logger.WorkItemNotFound(query.WorkItemId);
            return Error.NotFound("WorkItem.NotFound", $"Work item '{query.WorkItemId}' was not found.");
        }

        var dto = projection.ToContract();
        _logger.WorkItemDetailRetrieved(dto.WorkItemId);

        return Result<WorkItemDetailDto>.Success(dto);
    }
}
