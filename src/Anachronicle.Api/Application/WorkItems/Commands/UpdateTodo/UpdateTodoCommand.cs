using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;

/// <summary>
/// Command to toggle the completion state of a specific todo item belonging to a work item.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
/// <param name="TodoId">The unique identifier of the todo item.</param>
/// <param name="IsCompleted">The target completion state.</param>
public record UpdateTodoCommand(string WorkItemId, int TodoId, bool IsCompleted)
    : ICommand<Result<UpdateTodoResult>>;
