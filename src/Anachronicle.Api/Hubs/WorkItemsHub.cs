using Anachronicle.Contracts.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace Anachronicle.Api.Hubs;

/// <summary>
/// Strongly-typed SignalR hub providing real-time work item notifications and lifecycle events to connected clients.
/// </summary>
public class WorkItemsHub : Hub<IWorkItemsClient>
{
}
