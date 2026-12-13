using Anachronicle.Contracts.WorkItems;

namespace Anachronicle.Client;

/// <summary>
/// Host-agnostic client interface for real-time work item synchronization over SignalR.
/// </summary>
public interface IWorkItemRealtimeClient : IAsyncDisposable
{
    /// <summary>
    /// Gets a value indicating whether the client is currently connected to the SignalR hub.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets the current connection lifecycle state.
    /// </summary>
    RealtimeConnectionState State { get; }

    /// <summary>
    /// Event triggered when a new work item is created and broadcast by the server.
    /// </summary>
    event Func<WorkItemDto, Task>? OnWorkItemCreated;

    /// <summary>
    /// Event triggered when an existing work item is updated and broadcast by the server.
    /// </summary>
    event Func<WorkItemDto, Task>? OnWorkItemUpdated;

    /// <summary>
    /// Event triggered when the SignalR connection state changes.
    /// </summary>
    event Action<RealtimeConnectionState>? OnStateChanged;

    /// <summary>
    /// Starts the real-time SignalR connection.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous start operation.</returns>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops the real-time SignalR connection.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous stop operation.</returns>
    Task StopAsync(CancellationToken cancellationToken = default);
}
