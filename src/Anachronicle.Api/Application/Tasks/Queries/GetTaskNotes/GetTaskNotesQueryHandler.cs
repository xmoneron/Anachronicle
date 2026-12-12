using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;

/// <summary>
/// Handles <see cref="GetTaskNotesQuery"/> by fetching paginated chronological notes for a task.
/// </summary>
public class GetTaskNotesQueryHandler : IQueryHandler<GetTaskNotesQuery, Result<TaskNotesDto>>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskNotesQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public GetTaskNotesQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetTaskNotesQueryHandler> logger)
    {
        _ = dbContext;
        _ = logger;
    }

    /// <summary>
    /// Processes the task notes query.
    /// </summary>
    /// <param name="query">The query payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the paginated notes or failure details.</returns>
    public ValueTask<Result<TaskNotesDto>> Handle(
        GetTaskNotesQuery query,
        CancellationToken cancellationToken) => throw new NotImplementedException();
}
