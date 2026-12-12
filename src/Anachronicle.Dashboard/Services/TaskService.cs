using System.Net;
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
    /// Retrieves tasks and their checklist items from the API.
    /// </summary>
    /// <param name="includeCompleted">When <see langword="true"/>, includes completed tasks.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the tasks, or error details if retrieval fails.</returns>
    public async Task<TasksFetchResult> GetActiveTasksAsync(bool includeCompleted = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = includeCompleted ? "api/tasks?includeCompleted=true" : "api/tasks";
            var tasks = await _httpClient.GetFromJsonAsync<List<TaskViewModel>>(url, JsonOptions, cancellationToken);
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
    public async Task<TaskDetailFetchResult> GetTaskByIdAsync(string taskId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(taskId))
        {
            return new TaskDetailFetchResult(false, null, ErrorMessage: "Task identifier is required.");
        }

        try
        {
            using var response = await _httpClient.GetAsync($"api/tasks/{Uri.EscapeDataString(taskId.Trim())}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new TaskDetailFetchResult(false, null, IsNotFound: true, ErrorMessage: $"Task '{taskId}' was not found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return new TaskDetailFetchResult(false, null, ErrorMessage: $"API returned HTTP {(int)response.StatusCode}.");
            }

            var detail = await response.Content.ReadFromJsonAsync<TaskDetailViewModel>(JsonOptions, cancellationToken);
            if (detail is null)
            {
                return new TaskDetailFetchResult(false, null, ErrorMessage: "API returned an empty task detail payload.");
            }

            _logger.TaskDetailFetchSucceeded(detail.TaskId);
            return new TaskDetailFetchResult(true, detail);
        }
        catch (Exception ex)
        {
            _logger.TaskDetailFetchFailed(taskId, ex);
            return new TaskDetailFetchResult(false, null, ErrorMessage: ex.Message);
        }
    }

    /// <summary>
    /// Retrieves paginated chronological activity journal notes for a specific task from the API.
    /// </summary>
    /// <param name="taskId">The task identifier (e.g. TSK-1 or 1).</param>
    /// <param name="limit">Optional maximum number of most recent notes to return.</param>
    /// <param name="offset">Optional number of most recent notes to skip for pagination.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the paginated notes if found, or error/not-found details.</returns>
    public Task<TaskNotesFetchResult> GetTaskNotesAsync(string taskId, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
