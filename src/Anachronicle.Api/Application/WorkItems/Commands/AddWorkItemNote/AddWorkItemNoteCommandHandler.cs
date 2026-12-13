using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;

/// <summary>
/// Handles <see cref="AddWorkItemNoteCommand"/> by appending a work item note and broadcasting an update.
/// </summary>
public class AddWorkItemNoteCommandHandler : ICommandHandler<AddWorkItemNoteCommand, Result<AddWorkItemNoteResult>>
{
    private const string DefaultAuthor = "Agent";

    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<AddWorkItemNoteCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AddWorkItemNoteCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public AddWorkItemNoteCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<AddWorkItemNoteCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the add work item note command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the created note result or failure details.</returns>
    public async ValueTask<Result<AddWorkItemNoteResult>> Handle(
        AddWorkItemNoteCommand command,
        CancellationToken cancellationToken)
    {
        if (!WorkItemIdParser.TryParse(command.WorkItemId, out var numericId))
        {
            return Error.Validation("WorkItem.InvalidId", $"Invalid work item identifier format '{command.WorkItemId}'.");
        }

        var workItem = await _dbContext.WorkItems
            .Include(w => w.Todos)
            .FirstOrDefaultAsync(w => w.Id == numericId, cancellationToken);

        if (workItem is null)
        {
            _logger.WorkItemNotFound(command.WorkItemId);
            return Error.NotFound("WorkItem.NotFound", $"Work item '{command.WorkItemId}' was not found.");
        }

        var now = _timeProvider.GetUtcNow();
        var author = string.IsNullOrWhiteSpace(command.Author) ? DefaultAuthor : command.Author.Trim();
        var note = new WorkItemNote
        {
            WorkItemId = workItem.Id,
            Content = command.Content.Trim(),
            Author = author,
            CreatedAtUtc = now
        };

        _dbContext.WorkItemNotes.Add(note);
        workItem.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new WorkItemUpdatedEvent(workItem.ToWorkItemDto(), now), cancellationToken);
        _logger.WorkItemNoteAdded(note.Id, workItem.WorkItemId, note.Author);

        return new AddWorkItemNoteResult(
            workItem.WorkItemId,
            note.Id,
            note.Author,
            note.CreatedAtUtc,
            workItem.UpdatedAtUtc);
    }
}
