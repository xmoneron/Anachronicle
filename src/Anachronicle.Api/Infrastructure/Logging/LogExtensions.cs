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
    /// Logs an informational message when active work items are retrieved.
    /// </summary>
    [LoggerMessage(EventId = 5, Level = LogLevel.Information, Message = "Retrieved {WorkItemCount} active work items from database.")]
    public static partial void ActiveWorkItemsRetrieved(this ILogger logger, int workItemCount);

    /// <summary>
    /// Logs an informational message when a WorkItemCreated event is broadcast over SignalR.
    /// </summary>
    [LoggerMessage(EventId = 6, Level = LogLevel.Information, Message = "Broadcasted WorkItemCreated event for work item {WorkItemId} to SignalR clients.")]
    public static partial void WorkItemCreatedBroadcasted(this ILogger logger, string workItemId);

    /// <summary>
    /// Logs a warning message when broadcasting a WorkItemCreated event over SignalR fails.
    /// </summary>
    [LoggerMessage(EventId = 7, Level = LogLevel.Warning, Message = "Failed to broadcast WorkItemCreated event for work item {WorkItemId} to SignalR clients.")]
    public static partial void WorkItemCreatedBroadcastFailed(this ILogger logger, string workItemId, Exception exception);

    /// <summary>
    /// Logs an informational message when active work item summaries are retrieved.
    /// </summary>
    [LoggerMessage(EventId = 8, Level = LogLevel.Information, Message = "Retrieved {WorkItemCount} active work item summaries from database.")]
    public static partial void ActiveWorkItemSummariesRetrieved(this ILogger logger, int workItemCount);

    /// <summary>
    /// Logs an informational message when a work item detail record is retrieved.
    /// </summary>
    [LoggerMessage(EventId = 9, Level = LogLevel.Information, Message = "Retrieved full detail for work item {WorkItemId}.")]
    public static partial void WorkItemDetailRetrieved(this ILogger logger, string workItemId);

    /// <summary>
    /// Logs an informational message when a requested work item identifier is not found.
    /// </summary>
    [LoggerMessage(EventId = 10, Level = LogLevel.Information, Message = "Work item {WorkItemId} was not found.")]
    public static partial void WorkItemNotFound(this ILogger logger, string workItemId);

    /// <summary>
    /// Logs an informational message when a WorkItemUpdated event is broadcast over SignalR.
    /// </summary>
    [LoggerMessage(EventId = 11, Level = LogLevel.Information, Message = "Broadcasted WorkItemUpdated event for work item {WorkItemId} to SignalR clients.")]
    public static partial void WorkItemUpdatedBroadcasted(this ILogger logger, string workItemId);

    /// <summary>
    /// Logs a warning message when broadcasting a WorkItemUpdated event over SignalR fails.
    /// </summary>
    [LoggerMessage(EventId = 12, Level = LogLevel.Warning, Message = "Failed to broadcast WorkItemUpdated event for work item {WorkItemId} to SignalR clients.")]
    public static partial void WorkItemUpdatedBroadcastFailed(this ILogger logger, string workItemId, Exception exception);

    /// <summary>
    /// Logs an informational message when a todo item completion state is updated.
    /// </summary>
    [LoggerMessage(EventId = 13, Level = LogLevel.Information, Message = "Updated todo {TodoId} on work item {WorkItemId} to IsCompleted={IsCompleted}.")]
    public static partial void TodoUpdated(this ILogger logger, int todoId, string workItemId, bool isCompleted);

    /// <summary>
    /// Logs an informational message when a new todo item is added to a work item.
    /// </summary>
    [LoggerMessage(EventId = 14, Level = LogLevel.Information, Message = "Added todo {TodoId} to work item {WorkItemId}.")]
    public static partial void TodoAdded(this ILogger logger, int todoId, string workItemId);

    /// <summary>
    /// Logs an informational message when a work item lifecycle status transitions.
    /// </summary>
    [LoggerMessage(EventId = 15, Level = LogLevel.Information, Message = "Transitioned work item {WorkItemId} status from {PreviousStatus} to {NewStatus}.")]
    public static partial void WorkItemStatusUpdated(this ILogger logger, string workItemId, string previousStatus, string newStatus);

    /// <summary>
    /// Logs an informational message when a work item living context summary is updated.
    /// </summary>
    [LoggerMessage(EventId = 16, Level = LogLevel.Information, Message = "Updated context summary for work item {WorkItemId} ({ContextLength} chars).")]
    public static partial void WorkItemContextUpdated(this ILogger logger, string workItemId, int contextLength);

    /// <summary>
    /// Logs an informational message when a chronological progress note is appended to a work item.
    /// </summary>
    [LoggerMessage(EventId = 17, Level = LogLevel.Information, Message = "Added note {NoteId} to work item {WorkItemId} by {Author}.")]
    public static partial void WorkItemNoteAdded(this ILogger logger, int noteId, string workItemId, string author);

    /// <summary>
    /// Logs an informational message when chronological work item notes are retrieved.
    /// </summary>
    [LoggerMessage(EventId = 18, Level = LogLevel.Information, Message = "Retrieved {ReturnedCount} of {TotalCount} notes for work item {WorkItemId}.")]
    public static partial void WorkItemNotesRetrieved(this ILogger logger, string workItemId, int returnedCount, int totalCount);

    /// <summary>
    /// Logs an informational message when a new work item is initialized.
    /// </summary>
    [LoggerMessage(EventId = 19, Level = LogLevel.Information, Message = "Initialized work item {WorkItemId} ({WorkItemType}) with {TodoCount} todos.")]
    public static partial void WorkItemInitialized(this ILogger logger, string workItemId, string workItemType, int todoCount);
}
