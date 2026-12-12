using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;

/// <summary>
/// Handles <see cref="AddTaskNoteCommand"/> by appending a task note and broadcasting a task update.
/// </summary>
public class AddTaskNoteCommandHandler : ICommandHandler<AddTaskNoteCommand, Result<AddTaskNoteResult>>
{
    private const string DefaultAuthor = "Agent";

    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<AddTaskNoteCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AddTaskNoteCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public AddTaskNoteCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<AddTaskNoteCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the add task note command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the created note result or failure details.</returns>
    public async ValueTask<Result<AddTaskNoteResult>> Handle(
        AddTaskNoteCommand command,
        CancellationToken cancellationToken)
    {
        if (!TaskIdParser.TryParse(command.TaskId, out var numericId))
        {
            return Error.Validation("Task.InvalidId", $"Invalid task identifier format '{command.TaskId}'.");
        }

        var task = await _dbContext.Tasks
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Id == numericId, cancellationToken);

        if (task is null)
        {
            _logger.TaskNotFound(command.TaskId);
            return Error.NotFound("Task.NotFound", $"Task '{command.TaskId}' was not found.");
        }

        var now = _timeProvider.GetUtcNow();
        var author = string.IsNullOrWhiteSpace(command.Author) ? DefaultAuthor : command.Author.Trim();
        var note = new TaskNote
        {
            TaskRecordId = task.Id,
            Content = command.Content.Trim(),
            Author = author,
            CreatedAtUtc = now
        };

        _dbContext.TaskNotes.Add(note);
        task.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new TaskUpdatedEvent(task.ToResponseDto(), now), cancellationToken);
        _logger.TaskNoteAdded(note.Id, task.TaskId, note.Author);

        return new AddTaskNoteResult(
            task.TaskId,
            note.Id,
            note.Author,
            note.CreatedAtUtc,
            task.UpdatedAtUtc);
    }
}
