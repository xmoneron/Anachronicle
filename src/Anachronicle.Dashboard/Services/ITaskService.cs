using Anachronicle.Dashboard.Models;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service interface for retrieving task data from the backend Anachronicle API.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Retrieves the list of currently active tasks and their checklist items.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the list of active tasks if successful, or error details.</returns>
    Task<TasksFetchResult> GetActiveTasksAsync(CancellationToken cancellationToken = default);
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
