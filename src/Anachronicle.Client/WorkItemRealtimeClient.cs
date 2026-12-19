using Anachronicle.Contracts.Realtime;
using Anachronicle.Contracts.WorkItems;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Anachronicle.Client;

/// <summary>
/// Host-agnostic SignalR client managing a real-time connection to the Anachronicle work items hub.
/// </summary>
public sealed class WorkItemRealtimeClient : IWorkItemRealtimeClient
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);

    private readonly HubConnection _hubConnection;
    private readonly ILogger<WorkItemRealtimeClient> _logger;
    private readonly WorkItemEventDispatcher _dispatcher;
    private readonly CancellationTokenSource _cts = new();
    private int _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemRealtimeClient"/> class.
    /// </summary>
    /// <param name="options">Client options providing the API base address.</param>
    /// <param name="logger">The logger instance.</param>
    public WorkItemRealtimeClient(
        IOptions<AnachronicleClientOptions> options,
        ILogger<WorkItemRealtimeClient> logger)
    {
        _logger = logger;
        _dispatcher = new WorkItemEventDispatcher(logger);

        var hubUri = new Uri(options.Value.BaseAddress.NormalizeBaseAddress(), "hubs/work-items");

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(hubUri)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.Reconnecting += HandleReconnectingAsync;
        _hubConnection.Reconnected += HandleReconnectedAsync;
        _hubConnection.Closed += HandleClosedAsync;

        _hubConnection.On<WorkItemDto>(nameof(IWorkItemsClient.WorkItemCreated), _dispatcher.DispatchCreatedAsync);
        _hubConnection.On<WorkItemDto>(nameof(IWorkItemsClient.WorkItemUpdated), _dispatcher.DispatchUpdatedAsync);
    }

    /// <inheritdoc />
    public bool IsConnected => State == RealtimeConnectionState.Connected;

    /// <inheritdoc />
    public RealtimeConnectionState State { get; private set; } = RealtimeConnectionState.Disconnected;

    /// <inheritdoc />
    public event Func<WorkItemDto, Task>? OnWorkItemCreated
    {
        add => _dispatcher.OnWorkItemCreated += value;
        remove => _dispatcher.OnWorkItemCreated -= value;
    }

    /// <inheritdoc />
    public event Func<WorkItemDto, Task>? OnWorkItemUpdated
    {
        add => _dispatcher.OnWorkItemUpdated += value;
        remove => _dispatcher.OnWorkItemUpdated -= value;
    }

    /// <inheritdoc />
    public event Action<RealtimeConnectionState>? OnStateChanged;

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        _ = Task.Run(() => ConnectWithRetryAsync(_cts.Token), cancellationToken);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _cts.CancelAsync();

        if (IsConnected)
        {
            await _hubConnection.StopAsync(cancellationToken);
            TransitionState(RealtimeConnectionState.Disconnected);
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        await _cts.CancelAsync();
        await _hubConnection.DisposeAsync();
        _cts.Dispose();
    }

    private Task HandleReconnectingAsync(Exception? exception)
    {
        _logger.RealtimeReconnecting(exception);
        TransitionState(RealtimeConnectionState.Reconnecting);
        return Task.CompletedTask;
    }

    private Task HandleReconnectedAsync(string? connectionId)
    {
        _logger.RealtimeReconnected();
        TransitionState(RealtimeConnectionState.Connected);
        return Task.CompletedTask;
    }

    private Task HandleClosedAsync(Exception? exception)
    {
        _logger.RealtimeClosed(exception);
        TransitionState(RealtimeConnectionState.Disconnected);

        if (!_cts.IsCancellationRequested)
        {
            _ = Task.Run(() => ConnectWithRetryAsync(_cts.Token));
        }

        return Task.CompletedTask;
    }

    private void TransitionState(RealtimeConnectionState state)
    {
        State = state;
        OnStateChanged?.Invoke(state);
    }

    private async Task ConnectWithRetryAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && !IsConnected)
        {
            TransitionState(RealtimeConnectionState.Connecting);

            try
            {
                await _hubConnection.StartAsync(cancellationToken);
                _logger.RealtimeConnected();
                TransitionState(RealtimeConnectionState.Connected);
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.RealtimeStartFailed(ex);
                TransitionState(RealtimeConnectionState.Disconnected);
                await Task.Delay(RetryDelay, cancellationToken)
                    .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }
    }
}
