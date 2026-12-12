using Anachronicle.Api.Application.Tasks.Dtos;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Data transfer object representing the full read-only detail of a task.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="Title">The descriptive title of the task.</param>
/// <param name="Objective">The definition of done or primary objective.</param>
/// <param name="Type">The task classification type (Development, Analysis, General).</param>
/// <param name="Status">The current lifecycle status of the task.</param>
/// <param name="ContextSummary">Optional raw Markdown context or investigation notes.</param>
/// <param name="ParentTask">Optional lightweight reference to the parent task.</param>
/// <param name="CreatedAtUtc">Timestamp (UTC) when the task was created.</param>
/// <param name="UpdatedAtUtc">Timestamp (UTC) when the task was last updated.</param>
/// <param name="CompletedAtUtc">Timestamp (UTC) when the task was completed, if applicable.</param>
/// <param name="Todos">The ordered collection of checklist items associated with the task.</param>
/// <param name="SubTasks">The collection of lightweight sub-task references.</param>
/// <param name="NotesCount">The total number of activity journal notes associated with the task.</param>
public record TaskDetailDto(
    string TaskId,
    string Title,
    string Objective,
    string Type,
    string Status,
    string? ContextSummary,
    TaskReferenceDto? ParentTask,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    IReadOnlyList<TodoItemResponseDto> Todos,
    IReadOnlyList<TaskReferenceDto> SubTasks,
    int NotesCount
);
