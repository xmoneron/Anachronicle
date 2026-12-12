using Anachronicle.Dashboard.Models;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service interface for real-time task synchronization using SignalR.
/// </summary>
public interface ITaskRealtimeService : IAsyncDisposable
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
    /// Event triggered when a new task is created and broadcasted by the server.
    /// </summary>
    event Func<TaskViewModel, Task>? OnTaskCreated;

    /// <summary>
    /// Event triggered when an existing task is updated and broadcasted by the server.
    /// </summary>
    event Func<TaskViewModel, Task>? OnTaskUpdated;

    /// <summary>
    /// Event triggered when the SignalR connection state changes.
    /// </summary>
    event Action<RealtimeConnectionState>? OnStateChanged;

    /// <summary>
    /// Starts the real-time SignalR connection.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A completed Task.</returns>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops the real-time SignalR connection.
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A completed Task.</returns>
    Task StopAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents the connection lifecycle states for real-time SignalR communication.
/// </summary>
public enum RealtimeConnectionState
{
    /// <summary>
    /// The client is disconnected.
    /// </summary>
    Disconnected,

    /// <summary>
    /// The client is connecting.
    /// </summary>
    Connecting,

    /// <summary>
    /// The client is actively connected.
    /// </summary>
    Connected,

    /// <summary>
    /// The client is attempting to automatically reconnect.
    /// </summary>
    Reconnecting
}
