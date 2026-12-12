using Anachronicle.Dashboard.Models;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service interface for retrieving task data from the backend Anachronicle API.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Retrieves tasks and their checklist items (active only by default, or all when <paramref name="includeCompleted"/> is <see langword="true"/>).
    /// </summary>
    /// <param name="includeCompleted">When <see langword="true"/>, includes completed tasks.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the list of tasks if successful, or error details.</returns>
    Task<TasksFetchResult> GetActiveTasksAsync(bool includeCompleted = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the full read-only detail of a specific task by identifier.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1 or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the task detail if found, or error/not-found details.</returns>
    Task<TaskDetailFetchResult> GetTaskByIdAsync(string taskId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents the result of fetching tasks from the backend API.
/// </summary>
/// <param name="IsSuccess">Indicates whether the task retrieval succeeded.</param>
/// <param name="Tasks">The retrieved active tasks list.</param>
/// <param name="ErrorMessage">An optional error message when retrieval failed.</param>
public record TasksFetchResult(
    bool IsSuccess,
    IReadOnlyList<TaskViewModel> Tasks,
    string? ErrorMessage = null
);

/// <summary>
/// Represents the result of fetching a single task's full detail from the backend API.
/// </summary>
/// <param name="IsSuccess">Indicates whether the task detail retrieval succeeded.</param>
/// <param name="Task">The retrieved task detail view model, or <see langword="null"/> if not found or failed.</param>
/// <param name="IsNotFound">Indicates whether the task was not found (HTTP 404).</param>
/// <param name="ErrorMessage">An optional error message when retrieval failed.</param>
public record TaskDetailFetchResult(
    bool IsSuccess,
    TaskDetailViewModel? Task,
    bool IsNotFound = false,
    string? ErrorMessage = null
);
