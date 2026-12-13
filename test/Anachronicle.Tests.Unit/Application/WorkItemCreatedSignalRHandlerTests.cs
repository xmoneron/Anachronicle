using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Hubs;
using Anachronicle.Contracts.Realtime;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the SignalR broadcasting logic and error resilience of <see cref="WorkItemCreatedSignalRHandler"/>.
/// </summary>
public class WorkItemCreatedSignalRHandlerTests
{
    [Fact]
    public async Task Handle_WhenCalled_BroadcastsWorkItemToAllSignalRClients()
    {
        // Arrange
        var hubContext = Substitute.For<IHubContext<WorkItemsHub, IWorkItemsClient>>();
        var clients = Substitute.For<IHubClients<IWorkItemsClient>>();
        var clientProxy = Substitute.For<IWorkItemsClient>();

        hubContext.Clients.Returns(clients);
        clients.All.Returns(clientProxy);

        var handler = new WorkItemCreatedSignalRHandler(hubContext, NullLogger<WorkItemCreatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var workItemDto = new WorkItemDto("WRK-1", "Test", "Obj", WorkItemType.Development, WorkItemStatus.Open, null, null, now, now, []);
        var notification = new WorkItemCreatedEvent(workItemDto, now);

        // Act
        await handler.Handle(notification, CancellationToken.None);

        // Assert
        await clientProxy.Received(1).WorkItemCreated(workItemDto);
    }

    [Fact]
    public async Task Handle_WhenSignalRThrows_AbsorbsExceptionAndDoesNotThrow()
    {
        // Arrange
        var hubContext = Substitute.For<IHubContext<WorkItemsHub, IWorkItemsClient>>();
        var clients = Substitute.For<IHubClients<IWorkItemsClient>>();
        var clientProxy = Substitute.For<IWorkItemsClient>();

        hubContext.Clients.Returns(clients);
        clients.All.Returns(clientProxy);

        clientProxy.WorkItemCreated(Arg.Any<WorkItemDto>())
            .Throws(new InvalidOperationException("Connection lost"));

        var handler = new WorkItemCreatedSignalRHandler(hubContext, NullLogger<WorkItemCreatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var workItemDto = new WorkItemDto("WRK-1", "Test", "Obj", WorkItemType.Development, WorkItemStatus.Open, null, null, now, now, []);
        var notification = new WorkItemCreatedEvent(workItemDto, now);

        // Act
        var act = () => handler.Handle(notification, CancellationToken.None).AsTask();

        // Assert
        await act.Should().NotThrowAsync();
    }
}
