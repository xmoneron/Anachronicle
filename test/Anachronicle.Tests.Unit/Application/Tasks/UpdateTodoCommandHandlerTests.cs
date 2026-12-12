using Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;
using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.Tasks;

/// <summary>
/// Unit tests verifying todo toggling, task scoping, idempotence, and event publishing in <see cref="UpdateTodoCommandHandler"/>.
/// </summary>
public class UpdateTodoCommandHandlerTests
{
    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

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

        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            UpdatedAtUtc = initialUpdated,
            Todos = [new TodoItem { Description = "Write tests", OrderIndex = 0, IsCompleted = false }]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var todoId = task.Todos[0].Id;
        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task.TaskId, todoId, true), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateTodoResult(task.TaskId, todoId, "Write tests", true, fixedNow, fixedNow));

        await publisher.Received(1).Publish(
            Arg.Is<TaskUpdatedEvent>(e => e.Task.TaskId == task.TaskId && e.Task.Todos.Single().IsCompleted && e.OccurredAtUtc == fixedNow),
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

        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            Todos = [new TodoItem { Description = "Done step", OrderIndex = 0, IsCompleted = true, CompletedAtUtc = originalCompleted }]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task.TaskId, task.Todos[0].Id, true), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.CompletedAtUtc.Should().Be(originalCompleted);
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenReopeningTodo_ClearsCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            Todos = [new TodoItem { Description = "Done step", OrderIndex = 0, IsCompleted = true, CompletedAtUtc = fixedNow.AddHours(-1) }]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task.TaskId, task.Todos[0].Id, false), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.IsCompleted.Should().BeFalse();
        result.Value.CompletedAtUtc.Should().BeNull();
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenTodoBelongsToDifferentTask_ReturnsTodoNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();

        var task1 = new TaskRecord { Title = "Task 1", Objective = "DoD" };
        var task2 = new TaskRecord
        {
            Title = "Task 2",
            Objective = "DoD",
            Todos = [new TodoItem { Description = "Task 2 todo", OrderIndex = 0 }]
        };
        dbContext.Tasks.AddRange(task1, task2);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTodoCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTodoCommand(task1.TaskId, task2.Todos[0].Id, true), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Todo.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<TaskUpdatedEvent>(), Arg.Any<CancellationToken>());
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
        var result = await handler.Handle(new UpdateTodoCommand("TSK-999", 1, true), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }
}
