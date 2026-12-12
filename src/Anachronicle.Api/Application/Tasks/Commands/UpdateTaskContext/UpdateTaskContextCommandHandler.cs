using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;

/// <summary>
/// Handles <see cref="UpdateTaskContextCommand"/> by updating the task context summary and broadcasting a task update.
/// </summary>
public class UpdateTaskContextCommandHandler
    : ICommandHandler<UpdateTaskContextCommand, Result<UpdateTaskContextResult>>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskContextCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateTaskContextCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        ILogger<UpdateTaskContextCommandHandler> logger)
    {
        _ = dbContext;
        _ = publisher;
        _ = logger;
    }

    /// <summary>
    /// Processes the task context summary update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the context update result or failure details.</returns>
    public ValueTask<Result<UpdateTaskContextResult>> Handle(
        UpdateTaskContextCommand command,
        CancellationToken cancellationToken) => throw new NotImplementedException();
}
