using Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;
using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.WorkItems;

/// <summary>
/// Unit tests verifying todo toggling, task scoping, idempotence, and event publishing in <see cref="UpdateTodoCommandHandler"/>.
/// </summary>
public class UpdateTodoCommandHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenCompletingTodo_UpdatesStateTimestampsAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var initialUpdated = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var fixedNow = new DateTimeOffset(2026, 12, 12, 10, 15, 0, TimeSpan.Zero);

        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            UpdatedAtUtc = initialUpdated,
            Todos = [new TodoItem { Description = "Write tests", IsCompleted = false }]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var todoId = task.Todos[0].Id;
        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task.WorkItemId, todoId, true), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateTodoResult(task.WorkItemId, todoId, "Write tests", true, fixedNow, fixedNow));

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemUpdatedEvent>(e => e.WorkItem.WorkItemId == task.WorkItemId && e.WorkItem.Todos.Single().IsCompleted && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenAlreadyCompleted_PreservesOriginalCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var originalCompleted = new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero);
        var fixedNow = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            Todos = [new TodoItem { Description = "Done step", IsCompleted = true, CompletedAtUtc = originalCompleted }]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task.WorkItemId, task.Todos[0].Id, true), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.CompletedAtUtc.Should().Be(originalCompleted);
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenReopeningTodo_ClearsCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            Todos = [new TodoItem { Description = "Done step", IsCompleted = true, CompletedAtUtc = fixedNow.AddHours(-1) }]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task.WorkItemId, task.Todos[0].Id, false), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.IsCompleted.Should().BeFalse();
        result.Value.CompletedAtUtc.Should().BeNull();
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenTodoBelongsToDifferentTask_ReturnsTodoNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();

        var task1 = new WorkItem { Title = "Task 1", Objective = "DoD" };
        var task2 = new WorkItem
        {
            Title = "Task 2",
            Objective = "DoD",
            Todos = [new TodoItem { Description = "Task 2 todo" }]
        };
        dbContext.WorkItems.AddRange(task1, task2);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task1.WorkItemId, task2.Todos[0].Id, true), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Todo.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemUpdatedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand("WRK-999", 1, true), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }
}
