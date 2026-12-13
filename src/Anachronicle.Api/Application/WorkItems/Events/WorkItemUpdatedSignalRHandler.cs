using Anachronicle.Api.Hubs;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Contracts.Realtime;
using Mediator;
using Microsoft.AspNetCore.SignalR;

namespace Anachronicle.Api.Application.WorkItems.Events;

/// <summary>
/// Notification handler broadcasting <see cref="WorkItemUpdatedEvent"/> to all connected SignalR clients.
/// </summary>
public class WorkItemUpdatedSignalRHandler : INotificationHandler<WorkItemUpdatedEvent>
{
    private readonly IHubContext<WorkItemsHub, IWorkItemsClient> _hubContext;
    private readonly ILogger<WorkItemUpdatedSignalRHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemUpdatedSignalRHandler"/> class.
    /// </summary>
    /// <param name="hubContext">The strongly-typed SignalR hub context for broadcasting work item events.</param>
    /// <param name="logger">The logger instance.</param>
    public WorkItemUpdatedSignalRHandler(
        IHubContext<WorkItemsHub, IWorkItemsClient> hubContext,
        ILogger<WorkItemUpdatedSignalRHandler> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the work item update event by broadcasting the updated payload over SignalR.
    /// </summary>
    /// <param name="notification">The work item update domain event.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A completed <see cref="ValueTask"/>.</returns>
    public async ValueTask Handle(WorkItemUpdatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _hubContext.Clients.All.WorkItemUpdated(notification.WorkItem);
            _logger.WorkItemUpdatedBroadcasted(notification.WorkItem.WorkItemId);
        }
        catch (Exception ex)
        {
            _logger.WorkItemUpdatedBroadcastFailed(notification.WorkItem.WorkItemId, ex);
        }
    }
}
