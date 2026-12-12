using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Hubs;
using FluentAssertions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the SignalR broadcasting logic and error resilience of <see cref="TaskCreatedSignalRHandler"/>.
/// </summary>
public class TaskCreatedSignalRHandlerTests
{
    [Fact]
    public async Task Handle_WhenCalled_BroadcastsTaskToAllSignalRClients()
    {
        // Arrange
        var hubContext = Substitute.For<IHubContext<TasksHub>>();
        var clients = Substitute.For<IHubClients>();
        var clientProxy = Substitute.For<IClientProxy>();

        hubContext.Clients.Returns(clients);
        clients.All.Returns(clientProxy);

        var handler = new TaskCreatedSignalRHandler(hubContext, NullLogger<TaskCreatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var taskDto = new TaskResponseDto("TSK-1", "Test", "Obj", "Dev", "Open", null, null, now, now, []);
        var notification = new TaskCreatedEvent(taskDto, now);

        // Act
        await handler.Handle(notification, CancellationToken.None);

        // Assert
        await clientProxy.Received(1).SendCoreAsync(
            "TaskCreated",
            Arg.Is<object?[]>(args => args.Length == 1 && ReferenceEquals(args[0], taskDto)),
            Arg.Any<CancellationToken>()
        );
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

        var handler = new TaskCreatedSignalRHandler(hubContext, NullLogger<TaskCreatedSignalRHandler>.Instance);
        var now = DateTimeOffset.UtcNow;
        var taskDto = new TaskResponseDto("TSK-1", "Test", "Obj", "Dev", "Open", null, null, now, now, []);
        var notification = new TaskCreatedEvent(taskDto, now);

        // Act
        var act = () => handler.Handle(notification, CancellationToken.None).AsTask();

        // Assert
        await act.Should().NotThrowAsync();
    }
}
