using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;

/// <summary>
/// Handles <see cref="UpdateTodoCommand"/> by updating the target todo item and broadcasting a task update.
/// </summary>
public class UpdateTodoCommandHandler : ICommandHandler<UpdateTodoCommand, Result<UpdateTodoResult>>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTodoCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateTodoCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        ILogger<UpdateTodoCommandHandler> logger)
    {
        _ = dbContext;
        _ = publisher;
        _ = logger;
    }

    /// <summary>
    /// Processes the todo completion update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the update result or failure details.</returns>
    public ValueTask<Result<UpdateTodoResult>> Handle(
        UpdateTodoCommand command,
        CancellationToken cancellationToken) => throw new NotImplementedException();
}
