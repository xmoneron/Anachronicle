using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Handles the execution of <see cref="GetTaskByIdQuery"/> to retrieve full read-only task details.
/// </summary>
public class GetTaskByIdQueryHandler : IQueryHandler<GetTaskByIdQuery, Result<TaskDetailDto>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly ILogger<GetTaskByIdQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskByIdQueryHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query task records.</param>
    /// <param name="logger">The logger instance.</param>
    public GetTaskByIdQueryHandler(
        AnachronicleDbContext dbContext,
        ILogger<GetTaskByIdQueryHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the retrieval of full task details by identifier in read-only mode.
    /// </summary>
    /// <param name="query">The query containing the task identifier.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the task detail DTO, or a not found error if the task does not exist.</returns>
    public ValueTask<Result<TaskDetailDto>> Handle(
        GetTaskByIdQuery query,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
