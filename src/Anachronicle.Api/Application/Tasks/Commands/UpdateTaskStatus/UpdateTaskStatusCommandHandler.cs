using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;

/// <summary>
/// Handles <see cref="UpdateTaskStatusCommand"/> by updating the task lifecycle status and broadcasting a task update.
/// </summary>
public class UpdateTaskStatusCommandHandler
    : ICommandHandler<UpdateTaskStatusCommand, Result<UpdateTaskStatusResult>>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskStatusCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateTaskStatusCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        ILogger<UpdateTaskStatusCommandHandler> logger)
    {
        _ = dbContext;
        _ = publisher;
        _ = logger;
    }

    /// <summary>
    /// Processes the task status update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the status update result or failure details.</returns>
    public ValueTask<Result<UpdateTaskStatusResult>> Handle(
        UpdateTaskStatusCommand command,
        CancellationToken cancellationToken) => throw new NotImplementedException();
}
