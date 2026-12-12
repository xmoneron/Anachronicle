namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Provides strongly-typed, high-performance logger extensions for dashboard services.
/// </summary>
public static partial class DashboardLogExtensions
{
    /// <summary>
    /// Logs a warning when connecting to the Anachronicle API fails.
    /// </summary>
    [LoggerMessage(EventId = 101, Level = LogLevel.Warning, Message = "Failed to connect to Anachronicle API")]
    public static partial void ApiConnectionFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when active tasks are successfully fetched.
    /// </summary>
    [LoggerMessage(EventId = 102, Level = LogLevel.Information, Message = "Successfully fetched {TaskCount} active tasks from API")]
    public static partial void TasksFetchSucceeded(this ILogger logger, int taskCount);

    /// <summary>
    /// Logs a warning when fetching active tasks from the API fails.
    /// </summary>
    [LoggerMessage(EventId = 103, Level = LogLevel.Warning, Message = "Failed to fetch active tasks from Anachronicle API")]
    public static partial void TasksFetchFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when the real-time SignalR connection is established.
    /// </summary>
    [LoggerMessage(EventId = 104, Level = LogLevel.Information, Message = "Real-time SignalR connection established")]
    public static partial void RealtimeConnected(this ILogger logger);

    /// <summary>
    /// Logs a warning when the real-time SignalR connection is lost and attempting reconnection.
    /// </summary>
    [LoggerMessage(EventId = 105, Level = LogLevel.Warning, Message = "Real-time SignalR connection lost. Reconnecting...")]
    public static partial void RealtimeReconnecting(this ILogger logger, Exception? exception);

    /// <summary>
    /// Logs an informational message when the real-time SignalR connection is restored.
    /// </summary>
    [LoggerMessage(EventId = 106, Level = LogLevel.Information, Message = "Real-time SignalR connection restored")]
    public static partial void RealtimeReconnected(this ILogger logger);

    /// <summary>
    /// Logs a warning when the real-time SignalR connection is closed.
    /// </summary>
    [LoggerMessage(EventId = 107, Level = LogLevel.Warning, Message = "Real-time SignalR connection closed")]
    public static partial void RealtimeClosed(this ILogger logger, Exception? exception);

    /// <summary>
    /// Logs a warning when starting the real-time SignalR connection fails.
    /// </summary>
    [LoggerMessage(EventId = 108, Level = LogLevel.Warning, Message = "Failed to start real-time SignalR connection")]
    public static partial void RealtimeStartFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when a real-time TaskCreated event is received.
    /// </summary>
    [LoggerMessage(EventId = 109, Level = LogLevel.Information, Message = "Real-time TaskCreated event received for task {TaskId}")]
    public static partial void RealtimeTaskCreatedReceived(this ILogger logger, string taskId);

    /// <summary>
    /// Logs a warning when a real-time subscriber fails to process a task event.
    /// </summary>
    [LoggerMessage(EventId = 110, Level = LogLevel.Warning, Message = "Real-time subscriber failed while processing task event")]
    public static partial void RealtimeSubscriberFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when a single task detail is successfully fetched.
    /// </summary>
    [LoggerMessage(EventId = 111, Level = LogLevel.Information, Message = "Successfully fetched detail for task {TaskId} from API")]
    public static partial void TaskDetailFetchSucceeded(this ILogger logger, string taskId);

    /// <summary>
    /// Logs a warning when fetching a single task detail from the API fails.
    /// </summary>
    [LoggerMessage(EventId = 112, Level = LogLevel.Warning, Message = "Failed to fetch detail for task {TaskId} from Anachronicle API")]
    public static partial void TaskDetailFetchFailed(this ILogger logger, string taskId, Exception exception);

    /// <summary>
    /// Logs an informational message when a real-time TaskUpdated event is received.
    /// </summary>
    [LoggerMessage(EventId = 113, Level = LogLevel.Information, Message = "Real-time TaskUpdated event received for task {TaskId}")]
    public static partial void RealtimeTaskUpdatedReceived(this ILogger logger, string taskId);

    /// <summary>
    /// Logs an informational message when task notes are successfully fetched.
    /// </summary>
    [LoggerMessage(EventId = 114, Level = LogLevel.Information, Message = "Successfully fetched {Count} of {TotalCount} notes for task {TaskId} from API")]
    public static partial void TaskNotesFetchSucceeded(this ILogger logger, string taskId, int count, int totalCount);

    /// <summary>
    /// Logs a warning when fetching task notes from the API fails.
    /// </summary>
    [LoggerMessage(EventId = 115, Level = LogLevel.Warning, Message = "Failed to fetch notes for task {TaskId} from Anachronicle API")]
    public static partial void TaskNotesFetchFailed(this ILogger logger, string taskId, Exception exception);
}
