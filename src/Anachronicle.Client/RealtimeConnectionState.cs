namespace Anachronicle.Client;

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
