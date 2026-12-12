using Anachronicle.Dashboard.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace Anachronicle.Dashboard.Services;

/// <summary>
/// Service implementation managing a long-lived SignalR WebSocket connection to the API
/// and dispatching real-time task notifications to active Blazor circuits.
/// </summary>
public class TaskRealtimeService : ITaskRealtimeService, IHostedService
{
    private readonly HubConnection _hubConnection;
    private readonly ILogger<TaskRealtimeService> _logger;
    private readonly CancellationTokenSource _cts = new();
    private Task? _connectLoopTask;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskRealtimeService"/> class.
    /// </summary>
    /// <param name="configuration">Configuration used to resolve the API base address.</param>
    /// <param name="logger">The logger instance.</param>
    public TaskRealtimeService(IConfiguration configuration, ILogger<TaskRealtimeService> logger)
    {
        _logger = logger;

        var apiBaseUrl = configuration["ApiBaseUrl"] ?? "http://localhost:5000";
        var hubUri = new Uri(new Uri(apiBaseUrl.TrimEnd('/') + "/"), "hubs/tasks");

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(hubUri)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.Reconnecting += ex =>
        {
            State = RealtimeConnectionState.Reconnecting;
            _logger.RealtimeReconnecting(ex);
            OnStateChanged?.Invoke(State);
            return Task.CompletedTask;
        };

        _hubConnection.Reconnected += _ =>
        {
            State = RealtimeConnectionState.Connected;
            _logger.RealtimeReconnected();
            OnStateChanged?.Invoke(State);
            return Task.CompletedTask;
        };

        _hubConnection.Closed += ex =>
        {
            State = RealtimeConnectionState.Disconnected;
            _logger.RealtimeClosed(ex);
            OnStateChanged?.Invoke(State);

            if (!_cts.IsCancellationRequested)
            {
                _connectLoopTask = Task.Run(() => ConnectWithRetryAsync(_cts.Token));
            }

            return Task.CompletedTask;
        };

        _hubConnection.On<TaskViewModel>("TaskCreated", async task =>
        {
            _logger.RealtimeTaskCreatedReceived(task.TaskId);
            var handler = OnTaskCreated;
            if (handler is not null)
            {
                foreach (Func<TaskViewModel, Task> subscriber in handler.GetInvocationList().Cast<Func<TaskViewModel, Task>>())
                {
                    try
                    {
                        await subscriber(task);
                    }
                    catch (Exception ex)
                    {
                        _logger.RealtimeSubscriberFailed(ex);
                    }
                }
            }
        });
    }

    /// <inheritdoc />
    public bool IsConnected => State == RealtimeConnectionState.Connected;

    /// <inheritdoc />
    public RealtimeConnectionState State { get; private set; } = RealtimeConnectionState.Disconnected;

    /// <inheritdoc />
    public event Func<TaskViewModel, Task>? OnTaskCreated;

    /// <inheritdoc />
    public event Func<TaskViewModel, Task>? OnTaskUpdated
    {
        add { }
        remove { }
    }

    /// <inheritdoc />
    public event Action<RealtimeConnectionState>? OnStateChanged;

    /// <summary>
    /// Starts the background connection loop to maintain a persistent connection to the SignalR hub.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the start request.</param>
    /// <returns>A completed task representing the initialization of the hosted service.</returns>
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        _connectLoopTask = Task.Run(() => ConnectWithRetryAsync(_cts.Token), cancellationToken);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Stops the real-time SignalR connection gracefully.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the stop request.</param>
    /// <returns>A task representing the asynchronous stop operation.</returns>
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _cts.CancelAsync();

        if (State == RealtimeConnectionState.Connected)
        {
            await _hubConnection.StopAsync(cancellationToken);
            State = RealtimeConnectionState.Disconnected;
            OnStateChanged?.Invoke(State);
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await _cts.CancelAsync();
        _cts.Dispose();
        await _hubConnection.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    private async Task ConnectWithRetryAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && State != RealtimeConnectionState.Connected)
        {
            try
            {
                State = RealtimeConnectionState.Connecting;
                OnStateChanged?.Invoke(State);

                await _hubConnection.StartAsync(cancellationToken);
                State = RealtimeConnectionState.Connected;
                _logger.RealtimeConnected();
                OnStateChanged?.Invoke(State);
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                State = RealtimeConnectionState.Disconnected;
                _logger.RealtimeStartFailed(ex);
                OnStateChanged?.Invoke(State);

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
