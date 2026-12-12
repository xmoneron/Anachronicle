namespace Anachronicle.Api.Application.Tasks.Dtos;

/// <summary>
/// Lightweight reference to a parent or sub-task record.
/// </summary>
/// <param name="TaskId">The human-friendly task identifier (e.g. TSK-1).</param>
/// <param name="Title">The descriptive title of the referenced task.</param>
/// <param name="Status">The current lifecycle status of the referenced task.</param>
public record TaskReferenceDto(
    string TaskId,
    string Title,
    string Status
);
