using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTodo;

/// <summary>
/// Command to append a new pending todo item to an existing task checklist.
/// </summary>
/// <param name="TaskId">The task identifier (e.g. TSK-1, #1, or 1).</param>
/// <param name="Description">The actionable description of the new todo item.</param>
public record AddTodoCommand(string TaskId, string Description)
    : ICommand<Result<AddTodoResult>>;
