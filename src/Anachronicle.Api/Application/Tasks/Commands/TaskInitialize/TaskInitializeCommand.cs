using System.ComponentModel;
using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;

/// <summary>
/// Command to initialize a new task with its objective, context, and checklist items.
/// </summary>
/// <param name="Title">The title of the task.</param>
/// <param name="Objective">The definition of done (DoD) or main objective.</param>
/// <param name="Type">The task type (e.g., Development, Analysis, General). Defaults to Development if omitted.</param>
/// <param name="Context">Optional contextual notes or background information.</param>
/// <param name="InitialTodos">Optional initial checklist items to create for the task.</param>
/// <param name="ParentTaskId">Optional parent task identifier (e.g., TSK-1).</param>
public record TaskInitializeCommand(
    [property: Description("The title of the task.")] string Title,
    [property: Description("The definition of done (DoD) or main objective.")] string Objective,
    [property: Description("The task type (Development, Analysis, General).")] string? Type = null,
    [property: Description("Optional context or background information.")] string? Context = null,
    [property: Description("Optional initial checklist items.")] List<string>? InitialTodos = null,
    [property: Description("Optional parent task identifier (e.g., TSK-1).")] string? ParentTaskId = null)
    : ICommand<Result<TaskInitializeResult>>;
