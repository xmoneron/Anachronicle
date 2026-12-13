using Anachronicle.Api.Application.WorkItems.Commands.AddTodo;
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
/// Unit tests verifying todo appending and event publishing in <see cref="AddTodoCommandHandler"/>.
/// </summary>
public class AddTodoCommandHandlerTests
{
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

        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            Todos =
            [
                new TodoItem { Description = "First" },
                new TodoItem { Description = "Second" }
            ]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();
        var existingMaxId = task.Todos.Max(t => t.Id);

        var handler = new AddTodoCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<AddTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTodoCommand(task.WorkItemId, "  Follow-up action  "), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.WorkItemId.Should().Be(task.WorkItemId);
        result.Value.Description.Should().Be("Follow-up action");
        result.Value.TodoId.Should().BeGreaterThan(existingMaxId);
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemUpdatedEvent>(e => e.WorkItem.WorkItemId == task.WorkItemId && e.WorkItem.Todos.Count == 3 && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenTaskHasNoTodos_AppendsFirstTodo()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 11, 0, 0, TimeSpan.Zero);
        var task = new WorkItem { Title = "Empty checklist", Objective = "DoD" };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddTodoCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<AddTodoCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTodoCommand(task.WorkItemId, "First step"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TodoId.Should().BeGreaterThan(0);
        result.Value.Description.Should().Be("First step");
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);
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
        var result = await handler.Handle(new AddTodoCommand("WRK-404", "Step"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemUpdatedEvent>(), Arg.Any<CancellationToken>());
    }
}
