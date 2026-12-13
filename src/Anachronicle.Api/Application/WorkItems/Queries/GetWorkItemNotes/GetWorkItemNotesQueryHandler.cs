using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Contracts.WorkItems;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;

/// <summary>
/// Handles <see cref="GetWorkItemNotesQuery"/> by fetching paginated chronological notes for a work item.
/// </summary>
public class GetWorkItemNotesQueryHandler : IQueryHandler<GetWorkItemNotesQuery, Result<WorkItemNotesDto>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetWorkItemNotesQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetWorkItemNotesQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public GetWorkItemNotesQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetWorkItemNotesQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Processes the work item notes query.
    /// </summary>
    /// <param name="query">The query payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the paginated notes or failure details.</returns>
    public async ValueTask<Result<WorkItemNotesDto>> Handle(
        GetWorkItemNotesQuery query,
        CancellationToken cancellationToken)
    {
        if (!WorkItemIdParser.TryParse(query.WorkItemId, out var numericId))
        {
            return Error.Validation("WorkItem.InvalidId", $"Invalid work item identifier format '{query.WorkItemId}'.");
        }

        var workItemExists = await _dbContext.WorkItems
            .AsNoTracking()
            .AnyAsync(w => w.Id == numericId, cancellationToken);

        if (!workItemExists)
        {
            _logger.WorkItemNotFound(query.WorkItemId);
            return Error.NotFound("WorkItem.NotFound", $"Work item '{query.WorkItemId}' was not found.");
        }

        var workItemId = $"WRK-{numericId}";
        var baseQuery = _dbContext.WorkItemNotes
            .AsNoTracking()
            .Where(n => n.WorkItemId == numericId);

        var effectiveOffset = query.Offset ?? 0;
        var totalCount = await baseQuery.CountAsync(cancellationToken);
        if (totalCount == 0 || effectiveOffset >= totalCount)
        {
            _logger.WorkItemNotesRetrieved(workItemId, 0, totalCount);
            return new WorkItemNotesDto(workItemId, totalCount, false, []);
        }

        IQueryable<WorkItemNote> pageQuery = baseQuery
            .OrderByDescending(n => n.CreatedAtUtc)
            .ThenByDescending(n => n.Id);

        if (query.Limit.HasValue)
        {
            pageQuery = pageQuery.Skip(effectiveOffset).Take(query.Limit.Value);
        }

        var page = await pageQuery
            .Select(n => new WorkItemNoteDto(n.Id, n.Content, n.Author, n.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        page.Reverse();
        var hasMore = query.Limit.HasValue && (effectiveOffset + page.Count) < totalCount;

        _logger.WorkItemNotesRetrieved(workItemId, page.Count, totalCount);
        return new WorkItemNotesDto(workItemId, totalCount, hasMore, page);
    }
}
