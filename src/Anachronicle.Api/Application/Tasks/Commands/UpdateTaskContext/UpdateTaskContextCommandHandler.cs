using System.Globalization;
using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;

/// <summary>
/// Handles <see cref="UpdateTaskContextCommand"/> by updating the task context summary and broadcasting a task update.
/// </summary>
public class UpdateTaskContextCommandHandler
    : ICommandHandler<UpdateTaskContextCommand, Result<UpdateTaskContextResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<UpdateTaskContextCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskContextCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public UpdateTaskContextCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<UpdateTaskContextCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Processes the task context summary update command.
    /// </summary>
    /// <param name="command">The command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result{TValue}"/> containing the context update result or failure details.</returns>
    public async ValueTask<Result<UpdateTaskContextResult>> Handle(
        UpdateTaskContextCommand command,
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

        // Optimistic concurrency guard: reject the overwrite if another agent updated the task since the caller's last read.
        if (command.LastKnownUpdatedAtUtc.HasValue &&
            !MatchesMicrosecondPrecision(command.LastKnownUpdatedAtUtc.Value, task.UpdatedAtUtc))
        {
            return Error.Conflict(
                "Task.ConcurrencyConflict",
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Task '{task.TaskId}' was modified at {task.UpdatedAtUtc.UtcDateTime:O} (caller last saw {command.LastKnownUpdatedAtUtc.Value.UtcDateTime:O}). Refresh with task_get before updating."));
        }

        var previousUpdatedAtUtc = task.UpdatedAtUtc;
        var now = _timeProvider.GetUtcNow();

        task.ContextSummary = command.ContextSummary.Trim();
        task.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new TaskUpdatedEvent(task.ToResponseDto(), now), cancellationToken);
        _logger.TaskContextUpdated(task.TaskId, task.ContextSummary.Length);

        return new UpdateTaskContextResult(
            task.TaskId,
            task.ContextSummary.Length,
            previousUpdatedAtUtc,
            task.UpdatedAtUtc);
    }

    private static bool MatchesMicrosecondPrecision(DateTimeOffset expected, DateTimeOffset actual) =>
        expected.UtcTicks / TimeSpan.TicksPerMicrosecond == actual.UtcTicks / TimeSpan.TicksPerMicrosecond;
}
