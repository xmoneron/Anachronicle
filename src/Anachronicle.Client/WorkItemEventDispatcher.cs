using Anachronicle.Contracts.WorkItems;
using Microsoft.Extensions.Logging;

namespace Anachronicle.Client;

internal sealed class WorkItemEventDispatcher
{
    private readonly ILogger _logger;

    public WorkItemEventDispatcher(ILogger logger)
    {
        _logger = logger;
    }

    public event Func<WorkItemDto, Task>? OnWorkItemCreated;

    public event Func<WorkItemDto, Task>? OnWorkItemUpdated;

    public Task DispatchCreatedAsync(WorkItemDto workItem)
    {
        _logger.RealtimeWorkItemCreatedReceived(workItem.WorkItemId);
        return DispatchAsync(OnWorkItemCreated, workItem);
    }

    public Task DispatchUpdatedAsync(WorkItemDto workItem)
    {
        _logger.RealtimeWorkItemUpdatedReceived(workItem.WorkItemId);
        return DispatchAsync(OnWorkItemUpdated, workItem);
    }

    private Task DispatchAsync(Func<WorkItemDto, Task>? handler, WorkItemDto workItem)
    {
        if (handler is null)
        {
            return Task.CompletedTask;
        }

        var deliveries = handler
            .GetInvocationList()
            .Cast<Func<WorkItemDto, Task>>()
            .Select(subscriber => InvokeSafelyAsync(subscriber, workItem));

        return Task.WhenAll(deliveries);
    }

    private async Task InvokeSafelyAsync(Func<WorkItemDto, Task> subscriber, WorkItemDto workItem)
    {
        try
        {
            await subscriber(workItem);
        }
        catch (Exception ex)
        {
            _logger.RealtimeSubscriberFailed(ex);
        }
    }
}
