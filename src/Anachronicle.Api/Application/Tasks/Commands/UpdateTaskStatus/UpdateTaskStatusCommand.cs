using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;

/// <summary>
/// Command to transition a task to a new lifecycle status.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="Status">The target status (Open, InProgress, Paused, Blocked, or Completed).</param>
public record UpdateTaskStatusCommand(string TaskId, string Status)
    : ICommand<Result<UpdateTaskStatusResult>>;
