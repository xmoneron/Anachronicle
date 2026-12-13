namespace Anachronicle.Api.Infrastructure.Logging;

/// <summary>
/// Provides strongly-typed, high-performance logger extensions using source generators.
/// </summary>
public static partial class LogExtensions
{
    /// <summary>
    /// Logs a warning when the database connection check fails during health inspection.
    /// </summary>
    [LoggerMessage(EventId = 1, Level = LogLevel.Warning, Message = "Failed to connect to PostgreSQL database during health check")]
    public static partial void DatabaseHealthCheckFailed(this ILogger logger, Exception exception);

    /// <summary>
    /// Logs an informational message when applying pending PostgreSQL database migrations.
    /// </summary>
    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Applying PostgreSQL database migrations...")]
    public static partial void ApplyingDatabaseMigrations(this ILogger logger);

    /// <summary>
    /// Logs an informational message when the PostgreSQL database is ready.
    /// </summary>
    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "PostgreSQL database is ready.")]
    public static partial void DatabaseReady(this ILogger logger);

    /// <summary>
    /// Logs an informational message when active tasks are retrieved.
    /// </summary>
    [LoggerMessage(EventId = 5, Level = LogLevel.Information, Message = "Retrieved {TaskCount} active tasks from database.")]
    public static partial void ActiveTasksRetrieved(this ILogger logger, int taskCount);

    /// <summary>
    /// Logs an informational message when a TaskCreated event is broadcasted over SignalR.
    /// </summary>
    [LoggerMessage(EventId = 6, Level = LogLevel.Information, Message = "Broadcasted TaskCreated event for task {TaskId} to SignalR clients.")]
    public static partial void TaskCreatedBroadcasted(this ILogger logger, string taskId);

    /// <summary>
    /// Logs a warning message when broadcasting a TaskCreated event over SignalR fails.
    /// </summary>
    [LoggerMessage(EventId = 7, Level = LogLevel.Warning, Message = "Failed to broadcast TaskCreated event for task {TaskId} to SignalR clients.")]
    public static partial void TaskCreatedBroadcastFailed(this ILogger logger, string taskId, Exception exception);

    /// <summary>
    /// Logs an informational message when active task summaries are retrieved.
    /// </summary>
    [LoggerMessage(EventId = 8, Level = LogLevel.Information, Message = "Retrieved {TaskCount} active task summaries from database.")]
    public static partial void ActiveTaskSummariesRetrieved(this ILogger logger, int taskCount);

    /// <summary>
    /// Logs an informational message when a task detail record is retrieved.
    /// </summary>
    [LoggerMessage(EventId = 9, Level = LogLevel.Information, Message = "Retrieved full detail for task {TaskId}.")]
    public static partial void TaskDetailRetrieved(this ILogger logger, string taskId);

    /// <summary>
    /// Logs an informational message when a requested task identifier is not found.
    /// </summary>
    [LoggerMessage(EventId = 10, Level = LogLevel.Information, Message = "Task {TaskId} was not found.")]
    public static partial void TaskNotFound(this ILogger logger, string taskId);

    /// <summary>
    /// Logs an informational message when a TaskUpdated event is broadcasted over SignalR.
    /// </summary>
    [LoggerMessage(EventId = 11, Level = LogLevel.Information, Message = "Broadcasted TaskUpdated event for task {TaskId} to SignalR clients.")]
    public static partial void TaskUpdatedBroadcasted(this ILogger logger, string taskId);

    /// <summary>
    /// Logs a warning message when broadcasting a TaskUpdated event over SignalR fails.
    /// </summary>
    [LoggerMessage(EventId = 12, Level = LogLevel.Warning, Message = "Failed to broadcast TaskUpdated event for task {TaskId} to SignalR clients.")]
    public static partial void TaskUpdatedBroadcastFailed(this ILogger logger, string taskId, Exception exception);

    /// <summary>
    /// Logs an informational message when a todo item completion state is updated.
    /// </summary>
    [LoggerMessage(EventId = 13, Level = LogLevel.Information, Message = "Updated todo {TodoId} on task {TaskId} to IsCompleted={IsCompleted}.")]
    public static partial void TodoUpdated(this ILogger logger, int todoId, string taskId, bool isCompleted);

    /// <summary>
    /// Logs an informational message when a new todo item is added to a task.
    /// </summary>
    [LoggerMessage(EventId = 14, Level = LogLevel.Information, Message = "Added todo {TodoId} to task {TaskId}.")]
    public static partial void TodoAdded(this ILogger logger, int todoId, string taskId);

    /// <summary>
    /// Logs an informational message when a task lifecycle status transitions.
    /// </summary>
    [LoggerMessage(EventId = 15, Level = LogLevel.Information, Message = "Transitioned task {TaskId} status from {PreviousStatus} to {NewStatus}.")]
    public static partial void TaskStatusUpdated(this ILogger logger, string taskId, string previousStatus, string newStatus);

    /// <summary>
    /// Logs an informational message when a task living context summary is updated.
    /// </summary>
    [LoggerMessage(EventId = 16, Level = LogLevel.Information, Message = "Updated context summary for task {TaskId} ({ContextLength} chars).")]
    public static partial void TaskContextUpdated(this ILogger logger, string taskId, int contextLength);

    /// <summary>
    /// Logs an informational message when a chronological progress note is appended to a task.
    /// </summary>
    [LoggerMessage(EventId = 17, Level = LogLevel.Information, Message = "Added note {NoteId} to task {TaskId} by {Author}.")]
    public static partial void TaskNoteAdded(this ILogger logger, int noteId, string taskId, string author);

    /// <summary>
    /// Logs an informational message when chronological task notes are retrieved.
    /// </summary>
    [LoggerMessage(EventId = 18, Level = LogLevel.Information, Message = "Retrieved {ReturnedCount} of {TotalCount} notes for task {TaskId}.")]
    public static partial void TaskNotesRetrieved(this ILogger logger, string taskId, int returnedCount, int totalCount);

    /// <summary>
    /// Logs an informational message when a new task is initialized.
    /// </summary>
    [LoggerMessage(EventId = 19, Level = LogLevel.Information, Message = "Initialized task {TaskId} ({TaskType}) with {TodoCount} todos.")]
    public static partial void TaskInitialized(this ILogger logger, string taskId, string taskType, int todoCount);
}
