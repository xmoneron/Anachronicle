using Anachronicle.Client;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Thin hosted service adapter managing the lifecycle of <see cref="IWorkItemRealtimeClient"/> within the dashboard host.
/// </summary>
public sealed class WorkItemRealtimeHostedService : IHostedService
{
    private readonly IWorkItemRealtimeClient _realtimeClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemRealtimeHostedService"/> class.
    /// </summary>
    /// <param name="realtimeClient">The real-time SignalR client to start and stop with the host.</param>
    public WorkItemRealtimeHostedService(IWorkItemRealtimeClient realtimeClient)
    {
        _realtimeClient = realtimeClient;
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken) =>
        _realtimeClient.StartAsync(cancellationToken);

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) =>
        _realtimeClient.StopAsync(cancellationToken);
}
