using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;

/// <summary>
/// Handles <see cref="UpdateTaskStatusCommand"/> by updating the task lifecycle status and broadcasting a task update.
/// </summary>
public class UpdateTaskStatusCommandHandler
    : ICommandHandler<UpdateTaskStatusCommand, Result<UpdateTaskStatusResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<UpdateTaskStatusCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskStatusCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateTaskStatusCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<UpdateTaskStatusCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the task status update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the status update result or failure details.</returns>
    public async ValueTask<Result<UpdateTaskStatusResult>> Handle(
        UpdateTaskStatusCommand command,
        CancellationToken cancellationToken)
    {
        if (!UpdateTaskStatusCommandValidator.TryParseStatus(command.Status, out var targetStatus))
        {
            return Error.Validation("Task.InvalidStatus", $"Invalid task status '{command.Status}'.");
        }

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

        var previousStatus = task.Status.ToString();
        var now = _timeProvider.GetUtcNow();

        task.Status = targetStatus;
        task.CompletedAtUtc = targetStatus == TaskRecordStatus.Completed ? task.CompletedAtUtc ?? now : null;
        task.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new TaskUpdatedEvent(task.ToResponseDto(), now), cancellationToken);
        _logger.TaskStatusUpdated(task.TaskId, previousStatus, targetStatus.ToString());

        return new UpdateTaskStatusResult(
            task.TaskId,
            previousStatus,
            targetStatus.ToString(),
            task.CompletedAtUtc,
            task.UpdatedAtUtc);
    }
}
