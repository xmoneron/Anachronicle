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

namespace Anachronicle.Tests.Unit.Application.WorkItems;

/// <summary>
/// Unit tests verifying SignalR broadcasting and error resilience in <see cref="WorkItemUpdatedSignalRHandler"/>.
/// </summary>
public class WorkItemUpdatedSignalRHandlerTests
{
    [Fact]
    public async Task Handle_WhenCalled_BroadcastsWorkItemUpdatedToAllSignalRClients()
    {
        // Arrange
        var hubContext = Substitute.For<IHubContext<WorkItemsHub, IWorkItemsClient>>();
        var clients = Substitute.For<IHubClients<IWorkItemsClient>>();
        var clientProxy = Substitute.For<IWorkItemsClient>();

        hubContext.Clients.Returns(clients);
        clients.All.Returns(clientProxy);

        var handler = new WorkItemUpdatedSignalRHandler(hubContext, NullLogger<WorkItemUpdatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var workItemDto = new WorkItemDto("WRK-1", "Test", "Obj", WorkItemType.Development, WorkItemStatus.InProgress, null, null, now, now, []);
        var notification = new WorkItemUpdatedEvent(workItemDto, now);

        // Act
        await handler.Handle(notification, CancellationToken.None);

        // Assert
        await clientProxy.Received(1).WorkItemUpdated(workItemDto);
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

        clientProxy.WorkItemUpdated(Arg.Any<WorkItemDto>())
            .Throws(new InvalidOperationException("Connection lost"));

        var handler = new WorkItemUpdatedSignalRHandler(hubContext, NullLogger<WorkItemUpdatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var workItemDto = new WorkItemDto("WRK-1", "Test", "Obj", WorkItemType.Development, WorkItemStatus.InProgress, null, null, now, now, []);
        var notification = new WorkItemUpdatedEvent(workItemDto, now);

        // Act
        var act = () => handler.Handle(notification, CancellationToken.None).AsTask();

        // Assert
        await act.Should().NotThrowAsync();
    }
}
