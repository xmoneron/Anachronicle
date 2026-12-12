using System.Text.Json;
using Anachronicle.Dashboard.Models;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service implementation for fetching task records from the backend Anachronicle API.
/// </summary>
public class TaskService : ITaskService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ILogger<TaskService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client configured for communicating with the backend API.</param>
    /// <param name="logger">The logger instance.</param>
    public TaskService(HttpClient httpClient, ILogger<TaskService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves active tasks and their checklist items from the API.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the active tasks, or error details if retrieval fails.</returns>
    public async Task<TasksFetchResult> GetActiveTasksAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var tasks = await _httpClient.GetFromJsonAsync<List<TaskViewModel>>("api/tasks", JsonOptions, cancellationToken);
            var resultList = tasks ?? [];

            _logger.TasksFetchSucceeded(resultList.Count);
            return new TasksFetchResult(true, resultList);
        }
        catch (Exception ex)
        {
            _logger.TasksFetchFailed(ex);
            return new TasksFetchResult(false, [], ex.Message);
        }
    }

    /// <summary>
    /// Retrieves the full read-only detail of a specific task from the API.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1 or 1).</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the task detail if found, or error details.</returns>
    public Task<TaskDetailFetchResult> GetTaskByIdAsync(string taskId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
