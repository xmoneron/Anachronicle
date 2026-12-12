using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;

/// <summary>
/// Command to toggle the completion state of a specific todo item within a task.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="TodoId">The unique identifier of the todo item.</param>
/// <param name="IsCompleted">The target completion state.</param>
public record UpdateTodoCommand(string TaskId, int TodoId, bool IsCompleted)
    : ICommand<Result<UpdateTodoResult>>;
