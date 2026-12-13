using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the command execution and persistence logic of <see cref="WorkItemInitializeCommandHandler"/>.
/// </summary>
public class WorkItemInitializeCommandHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    private static WorkItemInitializeCommandHandler CreateHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider? timeProvider = null) =>
        new(
            dbContext,
            publisher,
            timeProvider ?? TimeProvider.System,
            NullLogger<WorkItemInitializeCommandHandler>.Instance);

    [Fact]
    public async Task Handle_WithoutTodos_PersistsTaskAndPublishesWorkItemCreatedEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);
        var handler = CreateHandler(dbContext, publisher, new FakeTimeProvider(fixedNow));
        var command = new WorkItemInitializeCommand(
            Title: "Unit test task",
            Objective: "Verify handler persistence",
            Type: "Development",
            Context: "Unit context");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.WorkItemId.Should().StartWith("WRK-");
        result.Value.Title.Should().Be("Unit test task");
        result.Value.Type.Should().Be("Development");
        result.Value.Status.Should().Be("Open");
        result.Value.TodoCount.Should().Be(0);
        result.Value.CreatedAtUtc.Should().Be(fixedNow);

        var savedTask = await dbContext.WorkItems.FirstOrDefaultAsync(t => t.Title == "Unit test task");
        savedTask.Should().NotBeNull();
        savedTask!.Objective.Should().Be("Verify handler persistence");
        savedTask.ContextSummary.Should().Be("Unit context");
        savedTask.CreatedAtUtc.Should().Be(fixedNow);
        savedTask.UpdatedAtUtc.Should().Be(fixedNow);

        // Assert that WorkItemCreatedEvent was published strictly with the persisted entity data
        await publisher.Received(1).Publish(
            Arg.Is<WorkItemCreatedEvent>(e =>
                e.WorkItem.WorkItemId == savedTask.WorkItemId &&
                e.WorkItem.Title == "Unit test task" &&
                e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Handle_WithTodos_PersistsOrderedTodosAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 13, 12, 30, 0, TimeSpan.Zero);
        var handler = CreateHandler(dbContext, publisher, new FakeTimeProvider(fixedNow));
        var command = new WorkItemInitializeCommand(
            Title: "Task with checklist",
            Objective: "Verify todos",
            InitialTodos: ["Step A", "Step B"]);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TodoCount.Should().Be(2);

        var savedTask = await dbContext.WorkItems.Include(t => t.Todos).FirstOrDefaultAsync(t => t.Title == "Task with checklist");
        savedTask.Should().NotBeNull();
        savedTask!.Todos.OrderBy(t => t.Id).Select(t => t.Description).Should().Equal("Step A", "Step B");
        savedTask.Todos.Should().OnlyContain(t => t.CreatedAtUtc == fixedNow);

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemCreatedEvent>(e => e.WorkItem.Todos.Count == 2 && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Handle_WithExistingParentWorkItemId_LinksParentAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var parentTask = new WorkItem
        {
            Title = "Parent Epic",
            Objective = "Epic objective",
            Type = WorkItemType.Development,
            Status = WorkItemStatus.Open,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.WorkItems.Add(parentTask);
        await dbContext.SaveChangesAsync();

        var publisher = Substitute.For<IPublisher>();
        var handler = CreateHandler(dbContext, publisher);
        var command = new WorkItemInitializeCommand(
            Title: "Subtask",
            Objective: "Subtask objective",
            ParentWorkItemId: parentTask.WorkItemId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var savedChild = await dbContext.WorkItems.FirstOrDefaultAsync(t => t.Title == "Subtask");
        savedChild.Should().NotBeNull();
        savedChild!.ParentWorkItemId.Should().Be(parentTask.Id);

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemCreatedEvent>(e => e.WorkItem.ParentWorkItemId == parentTask.WorkItemId),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Handle_WithNonExistentParentWorkItemId_DoesNotPublishEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = CreateHandler(dbContext, publisher);
        var command = new WorkItemInitializeCommand(
            Title: "Orphan",
            Objective: "Orphan objective",
            ParentWorkItemId: "WRK-9999");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
        result.Error!.Code.Should().Be("WorkItem.ParentNotFound");

        // Assert that NO event was published when validation/parent check fails
        await publisher.DidNotReceive().Publish(
            Arg.Any<WorkItemCreatedEvent>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Theory]
    [InlineData("999")]
    [InlineData("0")]
    public async Task Handle_WithInvalidType_ReturnsValidationFailureWithoutPublishing(string invalidType)
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = CreateHandler(dbContext, publisher);
        var command = new WorkItemInitializeCommand(
            Title: "Bad Type",
            Objective: "Verify safe enum parsing",
            Type: invalidType);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.InvalidType");
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemCreatedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithInvalidParentWorkItemIdFormat_ReturnsValidationFailureWithoutPublishing()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = CreateHandler(dbContext, publisher);
        var command = new WorkItemInitializeCommand(
            Title: "Bad Parent",
            Objective: "Verify parent id parsing",
            ParentWorkItemId: "not-a-valid-id");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.InvalidParentId");
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemCreatedEvent>(), Arg.Any<CancellationToken>());
    }
}
