using Anachronicle.Api.Application.Tasks.Commands.AddTodo;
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
/// Unit tests verifying todo appending and event publishing in <see cref="AddTodoCommandHandler"/>.
/// </summary>
public class AddTodoCommandHandlerTests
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
    public async Task Handle_WhenTaskHasExistingTodos_AppendsNewTodoAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 11, 0, 0, TimeSpan.Zero);

        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            Todos =
            [
                new TodoItem { Description = "First" },
                new TodoItem { Description = "Second" }
            ]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();
        var existingMaxId = task.Todos.Max(t => t.Id);

        var handler = new AddTodoCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<AddTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTodoCommand(task.TaskId, "  Follow-up action  "), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TaskId.Should().Be(task.TaskId);
        result.Value.Description.Should().Be("Follow-up action");
        result.Value.TodoId.Should().BeGreaterThan(existingMaxId);
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);

        await publisher.Received(1).Publish(
            Arg.Is<TaskUpdatedEvent>(e => e.Task.TaskId == task.TaskId && e.Task.Todos.Count == 3 && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenTaskHasNoTodos_AppendsFirstTodo()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 11, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Empty checklist", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddTodoCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<AddTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTodoCommand(task.TaskId, "First step"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TodoId.Should().BeGreaterThan(0);
        result.Value.Description.Should().Be("First step");
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new AddTodoCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<AddTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTodoCommand("TSK-404", "Step"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<TaskUpdatedEvent>(), Arg.Any<CancellationToken>());
    }
}
