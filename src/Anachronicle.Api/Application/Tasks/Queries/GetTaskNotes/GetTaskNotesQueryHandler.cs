using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;

/// <summary>
/// Handles <see cref="GetTaskNotesQuery"/> by fetching paginated chronological notes for a task.
/// </summary>
public class GetTaskNotesQueryHandler : IQueryHandler<GetTaskNotesQuery, Result<TaskNotesDto>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetTaskNotesQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskNotesQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public GetTaskNotesQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetTaskNotesQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Processes the task notes query.
    /// </summary>
    /// <param name="query">The query payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the paginated notes or failure details.</returns>
    public async ValueTask<Result<TaskNotesDto>> Handle(
        GetTaskNotesQuery query,
        CancellationToken cancellationToken)
    {
        if (!TaskIdParser.TryParse(query.TaskId, out var numericId))
        {
            return Error.Validation("Task.InvalidId", $"Invalid task identifier format '{query.TaskId}'.");
        }

        var taskExists = await _dbContext.Tasks
            .AsNoTracking()
            .AnyAsync(t => t.Id == numericId, cancellationToken);

        if (!taskExists)
        {
            _logger.TaskNotFound(query.TaskId);
            return Error.NotFound("Task.NotFound", $"Task '{query.TaskId}' was not found.");
        }

        var taskId = $"TSK-{numericId}";
        var baseQuery = _dbContext.TaskNotes
            .AsNoTracking()
            .Where(n => n.TaskRecordId == numericId);

        var effectiveOffset = query.Offset ?? 0;
        var totalCount = await baseQuery.CountAsync(cancellationToken);
        if (totalCount == 0 || effectiveOffset >= totalCount)
        {
            _logger.TaskNotesRetrieved(taskId, 0, totalCount);
            return new TaskNotesDto(taskId, totalCount, false, []);
        }

        IQueryable<TaskNote> pageQuery = baseQuery
            .OrderByDescending(n => n.CreatedAtUtc)
            .ThenByDescending(n => n.Id);

        if (query.Limit.HasValue)
        {
            pageQuery = pageQuery.Skip(effectiveOffset).Take(query.Limit.Value);
        }

        var page = await pageQuery
            .Select(n => new TaskNoteDto(n.Id, n.Content, n.Author, n.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        page.Reverse();
        var hasMore = query.Limit.HasValue && (effectiveOffset + page.Count) < totalCount;

        _logger.TaskNotesRetrieved(taskId, page.Count, totalCount);
        return new TaskNotesDto(taskId, totalCount, hasMore, page);
    }
}
