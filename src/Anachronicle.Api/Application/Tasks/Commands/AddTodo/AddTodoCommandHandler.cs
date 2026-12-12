using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTodo;

/// <summary>
/// Handles <see cref="AddTodoCommand"/> by appending a todo item and broadcasting a task update.
/// </summary>
public class AddTodoCommandHandler : ICommandHandler<AddTodoCommand, Result<AddTodoResult>>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddTodoCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="logger">The logger instance.</param>
    public AddTodoCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        ILogger<AddTodoCommandHandler> logger)
    {
        _ = dbContext;
        _ = publisher;
        _ = logger;
    }

    /// <summary>
    /// Processes the add todo command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the created todo result or failure details.</returns>
    public ValueTask<Result<AddTodoResult>> Handle(
        AddTodoCommand command,
        CancellationToken cancellationToken) => throw new NotImplementedException();
}
