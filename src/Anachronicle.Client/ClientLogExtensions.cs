using Microsoft.Extensions.Logging;

namespace Anachronicle.Client;

internal static partial class ClientLogExtensions
{
    [LoggerMessage(EventId = 201, Level = LogLevel.Warning, Message = "Failed to connect to Anachronicle API")]
    public static partial void ApiConnectionFailed(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 202, Level = LogLevel.Information, Message = "Successfully fetched {WorkItemCount} work items from API")]
    public static partial void WorkItemsFetchSucceeded(this ILogger logger, int workItemCount);

    [LoggerMessage(EventId = 203, Level = LogLevel.Warning, Message = "Failed to fetch work items from Anachronicle API")]
    public static partial void WorkItemsFetchFailed(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 204, Level = LogLevel.Information, Message = "Successfully fetched detail for work item {WorkItemId} from API")]
    public static partial void WorkItemDetailFetchSucceeded(this ILogger logger, string workItemId);

    [LoggerMessage(EventId = 205, Level = LogLevel.Warning, Message = "Failed to fetch detail for work item {WorkItemId} from Anachronicle API")]
    public static partial void WorkItemDetailFetchFailed(this ILogger logger, string workItemId, Exception exception);

    [LoggerMessage(EventId = 206, Level = LogLevel.Information, Message = "Successfully fetched {Count} of {TotalCount} notes for work item {WorkItemId} from API")]
    public static partial void WorkItemNotesFetchSucceeded(this ILogger logger, string workItemId, int count, int totalCount);

    [LoggerMessage(EventId = 207, Level = LogLevel.Warning, Message = "Failed to fetch notes for work item {WorkItemId} from Anachronicle API")]
    public static partial void WorkItemNotesFetchFailed(this ILogger logger, string workItemId, Exception exception);

    [LoggerMessage(EventId = 208, Level = LogLevel.Information, Message = "Real-time SignalR connection established")]
    public static partial void RealtimeConnected(this ILogger logger);

    [LoggerMessage(EventId = 209, Level = LogLevel.Warning, Message = "Real-time SignalR connection lost. Reconnecting...")]
    public static partial void RealtimeReconnecting(this ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 210, Level = LogLevel.Information, Message = "Real-time SignalR connection restored")]
    public static partial void RealtimeReconnected(this ILogger logger);

    [LoggerMessage(EventId = 211, Level = LogLevel.Warning, Message = "Real-time SignalR connection closed")]
    public static partial void RealtimeClosed(this ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 212, Level = LogLevel.Warning, Message = "Failed to start real-time SignalR connection")]
    public static partial void RealtimeStartFailed(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 213, Level = LogLevel.Information, Message = "Real-time WorkItemCreated event received for work item {WorkItemId}")]
    public static partial void RealtimeWorkItemCreatedReceived(this ILogger logger, string workItemId);

    [LoggerMessage(EventId = 214, Level = LogLevel.Information, Message = "Real-time WorkItemUpdated event received for work item {WorkItemId}")]
    public static partial void RealtimeWorkItemUpdatedReceived(this ILogger logger, string workItemId);

    [LoggerMessage(EventId = 215, Level = LogLevel.Warning, Message = "Real-time subscriber failed while processing work item event")]
    public static partial void RealtimeSubscriberFailed(this ILogger logger, Exception exception);
}
