using System.ComponentModel;
using Anachronicle.Api.Common.Results;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;

/// <summary>
/// Command to initialize a new work item with its objective, context, and checklist items.
/// </summary>
/// <param name="Title">The title of the work item.</param>
/// <param name="Objective">The definition of done (DoD) or main objective.</param>
/// <param name="Type">The work item type (e.g., Development, Analysis, General). Defaults to Development if omitted.</param>
/// <param name="Context">Optional contextual notes or background information.</param>
/// <param name="InitialTodos">Optional initial checklist items to create for the work item.</param>
/// <param name="ParentWorkItemId">Optional parent work item identifier (e.g., WRK-1).</param>
public record WorkItemInitializeCommand(
    [property: Description("The title of the work item.")] string Title,
    [property: Description("The definition of done (DoD) or main objective.")] string Objective,
    [property: Description("The work item type (Development, Analysis, General).")] string? Type = null,
    [property: Description("Optional context or background information.")] string? Context = null,
    [property: Description("Optional initial checklist items.")] List<string>? InitialTodos = null,
    [property: Description("Optional parent work item identifier (e.g., WRK-1).")] string? ParentWorkItemId = null)
    : ICommand<Result<WorkItemInitializeResult>>;
