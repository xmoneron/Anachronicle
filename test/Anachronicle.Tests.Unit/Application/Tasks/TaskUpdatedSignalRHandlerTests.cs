using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Hubs;
using FluentAssertions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.Tasks;

/// <summary>
/// Unit tests verifying SignalR broadcasting and error resilience in <see cref="TaskUpdatedSignalRHandler"/>.
/// </summary>
public class TaskUpdatedSignalRHandlerTests
{
    [Fact]
    public async Task Handle_WhenCalled_BroadcastsTaskUpdatedToAllSignalRClients()
    {
        // Arrange
        var hubContext = Substitute.For<IHubContext<TasksHub>>();
        var clients = Substitute.For<IHubClients>();
        var clientProxy = Substitute.For<IClientProxy>();

        hubContext.Clients.Returns(clients);
        clients.All.Returns(clientProxy);

        var handler = new TaskUpdatedSignalRHandler(hubContext, NullLogger<TaskUpdatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var taskDto = new TaskResponseDto("TSK-1", "Test", "Obj", "Development", "InProgress", null, null, now, now, []);
        var notification = new TaskUpdatedEvent(taskDto, now);

        // Act
        await handler.Handle(notification, CancellationToken.None);

        // Assert
        await clientProxy.Received(1).SendCoreAsync(
            "TaskUpdated",
            Arg.Is<object?[]>(args => args.Length == 1 && ReferenceEquals(args[0], taskDto)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenSignalRThrows_AbsorbsExceptionAndDoesNotThrow()
    {
        // Arrange
        var hubContext = Substitute.For<IHubContext<TasksHub>>();
        var clients = Substitute.For<IHubClients>();
        var clientProxy = Substitute.For<IClientProxy>();

        hubContext.Clients.Returns(clients);
        clients.All.Returns(clientProxy);

        clientProxy.SendCoreAsync(Arg.Any<string>(), Arg.Any<object?[]>(), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException("Connection lost"));

        var handler = new TaskUpdatedSignalRHandler(hubContext, NullLogger<TaskUpdatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var taskDto = new TaskResponseDto("TSK-1", "Test", "Obj", "Development", "InProgress", null, null, now, now, []);
        var notification = new TaskUpdatedEvent(taskDto, now);

        // Act
        var act = () => handler.Handle(notification, CancellationToken.None).AsTask();

        // Assert
        await act.Should().NotThrowAsync();
    }
}
