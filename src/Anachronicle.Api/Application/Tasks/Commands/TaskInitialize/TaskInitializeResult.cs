namespace Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;

/// <summary>
/// Result payload returned upon initializing a task.
/// </summary>
/// <param name="TaskId">The unique human-readable task identifier (e.g., TSK-1).</param>
/// <param name="Title">The descriptive title of the task.</param>
/// <param name="Type">The task classification type as a string.</param>
/// <param name="Status">The current lifecycle status of the task.</param>
/// <param name="TodoCount">The number of initial checklist items created.</param>
/// <param name="CreatedAtUtc">The UTC timestamp when the task was recorded.</param>
/// <param name="Message">A human-readable confirmation message.</param>
public record TaskInitializeResult(
    string TaskId,
    string Title,
    string Type,
    string Status,
    int TodoCount,
    DateTimeOffset CreatedAtUtc,
    string Message);
