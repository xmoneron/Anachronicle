using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;

/// <summary>
/// Handles the execution of <see cref="GetActiveTasksSummaryQuery"/> to retrieve lightweight active task summaries.
/// </summary>
public class GetActiveTasksSummaryQueryHandler
    : IQueryHandler<GetActiveTasksSummaryQuery, Result<IReadOnlyList<ActiveTaskSummaryDto>>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetActiveTasksSummaryQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetActiveTasksSummaryQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query task records.</param>
    /// <param name="logger">The logger instance.</param>
    public GetActiveTasksSummaryQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetActiveTasksSummaryQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the retrieval of lightweight summaries for all non-completed tasks, ordered by most recently updated first.
    /// </summary>
    /// <param name="query">The query object.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the list of active task summaries.</returns>
    public async ValueTask<Result<IReadOnlyList<ActiveTaskSummaryDto>>> Handle(
        GetActiveTasksSummaryQuery query,
        CancellationToken cancellationToken)
    {
        var projected = await _dbContext.Tasks
            .AsNoTracking()
            .Where(t => t.Status != TaskRecordStatus.Completed)
            .OrderByDescending(t => t.UpdatedAtUtc)
            .Select(t => new
            {
                t.Id,
                t.Title,
                t.Type,
                t.Status,
                CompletedTodosCount = t.Todos.Count(td => td.IsCompleted),
                TotalTodosCount = t.Todos.Count(),
                t.ParentTaskId,
                t.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var dtos = projected
            .Select(t => new ActiveTaskSummaryDto(
                TaskId: $"TSK-{t.Id}",
                Title: t.Title,
                Type: t.Type.ToString(),
                Status: t.Status.ToString(),
                CompletedTodosCount: t.CompletedTodosCount,
                TotalTodosCount: t.TotalTodosCount,
                ParentTaskId: t.ParentTaskId.HasValue ? $"TSK-{t.ParentTaskId.Value}" : null,
                UpdatedAtUtc: t.UpdatedAtUtc))
            .ToList();

        _logger.ActiveTaskSummariesRetrieved(dtos.Count);

        return Result<IReadOnlyList<ActiveTaskSummaryDto>>.Success(dtos);
    }
}
