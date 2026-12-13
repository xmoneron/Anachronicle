using Anachronicle.Api.Hubs;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Contracts.Realtime;
using Mediator;
using Microsoft.AspNetCore.SignalR;

namespace Anachronicle.Api.Application.WorkItems.Events;

/// <summary>
/// Notification handler broadcasting <see cref="WorkItemCreatedEvent"/> to all connected SignalR clients.
/// </summary>
public class WorkItemCreatedSignalRHandler : INotificationHandler<WorkItemCreatedEvent>
{
    private readonly IHubContext<WorkItemsHub, IWorkItemsClient> _hubContext;
    private readonly ILogger<WorkItemCreatedSignalRHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemCreatedSignalRHandler"/> class.
    /// </summary>
    /// <param name="hubContext">The strongly-typed SignalR hub context for broadcasting work item events.</param>
    /// <param name="logger">The logger instance.</param>
    public WorkItemCreatedSignalRHandler(
        IHubContext<WorkItemsHub, IWorkItemsClient> hubContext,
        ILogger<WorkItemCreatedSignalRHandler> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the work item creation event by broadcasting the full payload over SignalR.
    /// </summary>
    /// <param name="notification">The work item creation domain event.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A completed <see cref="ValueTask"/>.</returns>
    public async ValueTask Handle(WorkItemCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _hubContext.Clients.All.WorkItemCreated(notification.WorkItem);
            _logger.WorkItemCreatedBroadcasted(notification.WorkItem.WorkItemId);
        }
        catch (Exception ex)
        {
            _logger.WorkItemCreatedBroadcastFailed(notification.WorkItem.WorkItemId, ex);
        }
    }
}
