using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;

/// <summary>
/// Command to transition a work item to a new lifecycle status.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
/// <param name="Status">The target lifecycle status (Open, InProgress, Paused, Blocked, or Completed).</param>
public record UpdateWorkItemStatusCommand(string WorkItemId, string Status)
    : ICommand<Result<UpdateWorkItemStatusResult>>;
