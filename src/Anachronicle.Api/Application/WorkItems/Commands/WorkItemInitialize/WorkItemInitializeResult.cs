namespace Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;

/// <summary>
/// Result payload returned upon initializing a work item.
/// </summary>
/// <param name="WorkItemId">The unique human-readable work item identifier (e.g., WRK-1).</param>
/// <param name="Title">The descriptive title of the work item.</param>
/// <param name="Type">The work item classification type as a string.</param>
/// <param name="Status">The current lifecycle status of the work item.</param>
/// <param name="TodoCount">The number of initial checklist items created.</param>
/// <param name="CreatedAtUtc">The UTC timestamp when the work item was recorded.</param>
/// <param name="Message">A human-readable confirmation message.</param>
public record WorkItemInitializeResult(
    string WorkItemId,
    string Title,
    string Type,
    string Status,
    int TodoCount,
    DateTimeOffset CreatedAtUtc,
    string Message);
