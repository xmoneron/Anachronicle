using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the command execution and persistence logic of <see cref="TaskInitializeCommandHandler"/>.
/// </summary>
public class TaskInitializeCommandHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WithoutTodos_PersistsTaskAndPublishesTaskCreatedEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var mediator = Substitute.For<IMediator>();
        var handler = new TaskInitializeCommandHandler(dbContext, mediator);
        var command = new TaskInitializeCommand(
            Title: "Unit test task",
            Objective: "Verify handler persistence",
            Type: "Development",
            Context: "Unit context");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TaskId.Should().StartWith("TSK-");
        result.Value.Title.Should().Be("Unit test task");
        result.Value.Type.Should().Be("Development");
        result.Value.Status.Should().Be("Open");
        result.Value.TodoCount.Should().Be(0);

        var savedTask = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Title == "Unit test task");
        savedTask.Should().NotBeNull();
        savedTask!.Objective.Should().Be("Verify handler persistence");
        savedTask.ContextSummary.Should().Be("Unit context");

        // Assert that TaskCreatedEvent was published strictly with the persisted entity data
        await mediator.Received(1).Publish(
            Arg.Is<TaskCreatedEvent>(e => e.Task.TaskId == savedTask.TaskId && e.Task.Title == "Unit test task"),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Handle_WithTodos_PersistsOrderedTodosAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var mediator = Substitute.For<IMediator>();
        var handler = new TaskInitializeCommandHandler(dbContext, mediator);
        var command = new TaskInitializeCommand(
            Title: "Task with checklist",
            Objective: "Verify todos",
            InitialTodos: ["Step A", "Step B"]);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TodoCount.Should().Be(2);

        var savedTask = await dbContext.Tasks.Include(t => t.Todos).FirstOrDefaultAsync(t => t.Title == "Task with checklist");
        savedTask.Should().NotBeNull();
        savedTask!.Todos.Should().HaveCount(2);
        savedTask.Todos.Select(t => t.Description).Should().ContainInOrder("Step A", "Step B");
        savedTask.Todos.Select(t => t.OrderIndex).Should().ContainInOrder(0, 1);

        await mediator.Received(1).Publish(
            Arg.Is<TaskCreatedEvent>(e => e.Task.Todos.Count == 2),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Handle_WithExistingParentTaskId_LinksParentAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var parentTask = new TaskRecord
        {
            Title = "Parent Epic",
            Objective = "Epic objective",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.Tasks.Add(parentTask);
        await dbContext.SaveChangesAsync();

        var mediator = Substitute.For<IMediator>();
        var handler = new TaskInitializeCommandHandler(dbContext, mediator);
        var command = new TaskInitializeCommand(
            Title: "Subtask",
            Objective: "Subtask objective",
            ParentTaskId: parentTask.TaskId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var savedChild = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Title == "Subtask");
        savedChild.Should().NotBeNull();
        savedChild!.ParentTaskId.Should().Be(parentTask.Id);

        await mediator.Received(1).Publish(
            Arg.Is<TaskCreatedEvent>(e => e.Task.ParentTaskId == parentTask.TaskId),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Handle_WithNonExistentParentTaskId_DoesNotPublishEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var mediator = Substitute.For<IMediator>();
        var handler = new TaskInitializeCommandHandler(dbContext, mediator);
        var command = new TaskInitializeCommand(
            Title: "Orphan",
            Objective: "Orphan objective",
            ParentTaskId: "TSK-9999");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
        result.Error!.Code.Should().Be("Task.ParentNotFound");

        // Assert that NO event was published when validation/parent check fails
        await mediator.DidNotReceive().Publish(
            Arg.Any<TaskCreatedEvent>(),
            Arg.Any<CancellationToken>()
        );
    }
}
