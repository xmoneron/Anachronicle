using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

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
    /// Handles the retrieval of lightweight summaries for all non-completed tasks.
    /// </summary>
    /// <param name="query">The query object.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the list of active task summaries.</returns>
    public ValueTask<Result<IReadOnlyList<ActiveTaskSummaryDto>>> Handle(
        GetActiveTasksSummaryQuery query,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
