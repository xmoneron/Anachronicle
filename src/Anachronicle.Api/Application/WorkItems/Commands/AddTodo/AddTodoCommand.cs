using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Commands.AddTodo;

/// <summary>
/// Command to append a new pending todo item to an existing work item checklist.
/// </summary>
/// <param name="WorkItemId">The work item identifier (e.g. WRK-1, #1, or 1).</param>
/// <param name="Description">The actionable description of the new todo item.</param>
public record AddTodoCommand(string WorkItemId, string Description)
    : ICommand<Result<AddTodoResult>>;
