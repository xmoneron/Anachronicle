using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;

/// <summary>
/// Handles the execution of <see cref="GetActiveTasksQuery"/> to retrieve active tasks and their checklist items.
/// </summary>
public class GetActiveTasksQueryHandler : IQueryHandler<GetActiveTasksQuery, Result<IReadOnlyList<TaskResponseDto>>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetActiveTasksQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetActiveTasksQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query task records.</param>
    /// <param name="logger">The logger instance.</param>
    public GetActiveTasksQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetActiveTasksQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the retrieval of active tasks, filtering out completed tasks and ordering them antichronologically.
    /// </summary>
    /// <param name="query">The query object.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A successful result containing the list of active task DTOs.</returns>
    public async ValueTask<Result<IReadOnlyList<TaskResponseDto>>> Handle(
        GetActiveTasksQuery query,
        CancellationToken cancellationToken)
    {
        var tasksQuery = _dbContext.Tasks
            .AsNoTracking()
            .Include(t => t.Todos)
            .AsQueryable();

        if (!query.IncludeCompleted)
        {
            tasksQuery = tasksQuery.Where(t => t.Status != TaskRecordStatus.Completed);
        }

        var tasks = await tasksQuery
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = tasks.Select(t => new TaskResponseDto(
            TaskId: t.TaskId,
            Title: t.Title,
            Objective: t.Objective,
            Type: t.Type.ToString(),
            Status: t.Status.ToString(),
            ContextSummary: t.ContextSummary,
            ParentTaskId: t.ParentTaskId.HasValue ? $"TSK-{t.ParentTaskId.Value}" : null,
            CreatedAtUtc: t.CreatedAtUtc,
            UpdatedAtUtc: t.UpdatedAtUtc,
            Todos: t.Todos
                .OrderBy(td => td.OrderIndex)
                .Select(td => new TodoItemResponseDto(
                    Id: td.Id,
                    OrderIndex: td.OrderIndex,
                    Description: td.Description,
                    IsCompleted: td.IsCompleted,
                    CreatedAtUtc: td.CreatedAtUtc,
                    CompletedAtUtc: td.CompletedAtUtc
                ))
                .ToList()
        )).ToList();

        _logger.ActiveTasksRetrieved(dtos.Count);

        return Result<IReadOnlyList<TaskResponseDto>>.Success(dtos);
    }
}
