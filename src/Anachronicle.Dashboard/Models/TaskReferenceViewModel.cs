namespace Anachronicle.Dashboard.Models;

/// <summary>
/// Lightweight view model referencing a parent or sub-task record.
/// </summary>
/// <param name="TaskId">The readable task identifier (e.g. TSK-1).</param>
/// <param name="Title">The descriptive title of the referenced task.</param>
/// <param name="Status">The current lifecycle status of the referenced task.</param>
public record TaskReferenceViewModel(
    string TaskId,
    string Title,
    string Status
);
