using Anachronicle.Api.Hubs;
using Mediator;
using Microsoft.AspNetCore.SignalR;

namespace Anachronicle.Api.Application.Tasks.Events;

/// <summary>
/// Notification handler broadcasting <see cref="TaskUpdatedEvent"/> to all connected SignalR clients.
/// </summary>
public class TaskUpdatedSignalRHandler : INotificationHandler<TaskUpdatedEvent>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskUpdatedSignalRHandler"/> class.
    /// </summary>
    /// <param name="hubContext">The SignalR hub context for broadcasting task events.</param>
    /// <param name="logger">The logger instance.</param>
    public TaskUpdatedSignalRHandler(
        IHubContext<TasksHub> hubContext,
        ILogger<TaskUpdatedSignalRHandler> logger)
    {
        _ = hubContext;
        _ = logger;
    }

    /// <summary>
    /// Handles the task update event by broadcasting the updated task payload over SignalR.
    /// </summary>
    /// <param name="notification">The task update domain event.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A completed <see cref="ValueTask"/>.</returns>
    public ValueTask Handle(TaskUpdatedEvent notification, CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
