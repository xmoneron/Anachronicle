using Anachronicle.Api.Hubs;
using Anachronicle.Api.Infrastructure.Logging;
using Mediator;
using Microsoft.AspNetCore.SignalR;

namespace Anachronicle.Api.Application.Tasks.Events;

/// <summary>
/// Notification handler broadcasting <see cref="TaskCreatedEvent"/> to all connected SignalR clients.
/// </summary>
public class TaskCreatedSignalRHandler : INotificationHandler<TaskCreatedEvent>
{
    private readonly IHubContext<TasksHub> _hubContext;
    private readonly ILogger<TaskCreatedSignalRHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskCreatedSignalRHandler"/> class.
    /// </summary>
    /// <param name="hubContext">The SignalR hub context for broadcasting task events.</param>
    /// <param name="logger">The logger instance.</param>
    public TaskCreatedSignalRHandler(
        IHubContext<TasksHub> hubContext,
        ILogger<TaskCreatedSignalRHandler> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the task creation event by broadcasting the full task payload over SignalR.
    /// </summary>
    /// <param name="notification">The task creation domain event.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A completed ValueTask.</returns>
    public async ValueTask Handle(TaskCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("TaskCreated", notification.Task, cancellationToken);
            _logger.TaskCreatedBroadcasted(notification.Task.TaskId);
        }
        catch (Exception ex)
        {
            _logger.TaskCreatedBroadcastFailed(notification.Task.TaskId, ex);
        }
    }
}
