using Anachronicle.Contracts.WorkItems;

namespace Anachronicle.Contracts.Realtime;

/// <summary>
/// Strongly-typed SignalR client contract for real-time work item lifecycle notifications.
/// </summary>
public interface IWorkItemsClient
{
    /// <summary>
    /// Notifies connected clients that a new work item was created.
    /// </summary>
    /// <param name="workItem">The newly created work item payload.</param>
    /// <returns>A task representing the asynchronous notification.</returns>
    Task WorkItemCreated(WorkItemDto workItem);

    /// <summary>
    /// Notifies connected clients that an existing work item was updated.
    /// </summary>
    /// <param name="workItem">The updated work item payload.</param>
    /// <returns>A task representing the asynchronous notification.</returns>
    Task WorkItemUpdated(WorkItemDto workItem);
}
