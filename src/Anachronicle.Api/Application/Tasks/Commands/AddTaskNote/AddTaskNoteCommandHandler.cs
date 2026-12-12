using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;

/// <summary>
/// Handles <see cref="AddTaskNoteCommand"/> by appending a task note and broadcasting a task update.
/// </summary>
public class AddTaskNoteCommandHandler : ICommandHandler<AddTaskNoteCommand, Result<AddTaskNoteResult>>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddTaskNoteCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="logger">The logger instance.</param>
    public AddTaskNoteCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        ILogger<AddTaskNoteCommandHandler> logger)
    {
        _ = dbContext;
        _ = publisher;
        _ = logger;
    }

    /// <summary>
    /// Processes the add task note command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the created note result or failure details.</returns>
    public ValueTask<Result<AddTaskNoteResult>> Handle(
        AddTaskNoteCommand command,
        CancellationToken cancellationToken) => throw new NotImplementedException();
}
