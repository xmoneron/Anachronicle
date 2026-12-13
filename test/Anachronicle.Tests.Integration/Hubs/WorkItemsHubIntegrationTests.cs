using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
using Anachronicle.Contracts.WorkItems;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Mediator;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Anachronicle.Tests.Integration.Hubs;

/// <summary>
/// Integration tests verifying the real-time SignalR hub broadcasting when tasks are initialized.
/// </summary>
public class WorkItemsHubIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemsHubIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the test server and database.</param>
    public WorkItemsHubIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task InitializeWorkItem_WhenPersisted_BroadcastsWorkItemCreatedEventOverSignalR()
    {
        // Arrange: Create SignalR client connected via in-memory TestServer handler
        var hubConnection = new HubConnectionBuilder()
            .WithUrl(new Uri(_factory.Server.BaseAddress, "hubs/work-items"), options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .Build();

        var receivedTaskTcs = new TaskCompletionSource<WorkItemDto>();
        hubConnection.On<WorkItemDto>("WorkItemCreated", task =>
        {
            receivedTaskTcs.TrySetResult(task);
        });

        await hubConnection.StartAsync();

        // Act: Initialize a new task via Mediator (simulating the MCP tool execution)
        using var scope = _factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var command = new WorkItemInitializeCommand(
            Title: "Real-time Live Verification",
            Objective: "Verify instant push",
            Type: "Development",
            Context: "Live context",
            InitialTodos: ["Check connection", "Receive event"]
        );

        var result = await mediator.Send(command, CancellationToken.None);

        // Assert: Command succeeded
        result.IsSuccess.Should().BeTrue();

        // Assert: SignalR event received within 5 seconds without manual polling or HTTP round-trip
        var completedTask = await Task.WhenAny(receivedTaskTcs.Task, Task.Delay(TimeSpan.FromSeconds(5)));
        completedTask.Should().Be(receivedTaskTcs.Task, "SignalR event should be received within 5 seconds");

        var receivedTask = await receivedTaskTcs.Task;
        receivedTask.Should().NotBeNull();
        receivedTask.WorkItemId.Should().Be(result.Value.WorkItemId);
        receivedTask.Title.Should().Be("Real-time Live Verification");
        receivedTask.Type.Should().Be(WorkItemType.Development);
        receivedTask.Status.Should().Be(WorkItemStatus.Open);
        receivedTask.Todos.Should().HaveCount(2);

        // Cleanup
        await hubConnection.DisposeAsync();
    }
}
