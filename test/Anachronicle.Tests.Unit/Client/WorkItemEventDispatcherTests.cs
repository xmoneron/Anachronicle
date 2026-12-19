using Anachronicle.Client;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Client;

public class WorkItemEventDispatcherTests
{
    private static WorkItemDto CreateWorkItem(string id = "WRK-1")
    {
        var now = DateTimeOffset.UtcNow;
        return new WorkItemDto(id, "Title", "Obj", WorkItemType.Development, WorkItemStatus.Open, null, null, now, now, []);
    }

    [Fact]
    public async Task DispatchCreatedAsync_WhenOneSubscriberThrows_StillNotifiesOtherSubscribers()
    {
        var dispatcher = new WorkItemEventDispatcher(NullLogger.Instance);
        var received = new List<string>();

        dispatcher.OnWorkItemCreated += _ => throw new InvalidOperationException("Boom");
        dispatcher.OnWorkItemCreated += item =>
        {
            received.Add(item.WorkItemId);
            return Task.CompletedTask;
        };

        await dispatcher.DispatchCreatedAsync(CreateWorkItem("WRK-42"));

        received.Should().ContainSingle().Which.Should().Be("WRK-42");
    }

    [Fact]
    public async Task DispatchUpdatedAsync_WhenNoSubscribers_CompletesWithoutThrowing()
    {
        var dispatcher = new WorkItemEventDispatcher(NullLogger.Instance);

        var act = () => dispatcher.DispatchUpdatedAsync(CreateWorkItem("WRK-7"));

        await act.Should().NotThrowAsync();
    }
}
