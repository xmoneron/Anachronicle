using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;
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
/// Unit tests verifying lifecycle status transitions and <c>CompletedAtUtc</c> invariants in <see cref="UpdateTaskStatusCommandHandler"/>.
/// </summary>
public class UpdateTaskStatusCommandHandlerTests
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
    public async Task Handle_WhenTransitioningToCompleted_SetsCompletedAtUtcAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD", Status = TaskRecordStatus.InProgress };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskStatusCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTaskStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTaskStatusCommand(task.TaskId, "completed"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateTaskStatusResult(task.TaskId, "InProgress", "Completed", fixedNow, fixedNow));

        await publisher.Received(1).Publish(
            Arg.Is<TaskUpdatedEvent>(e => e.Task.TaskId == task.TaskId && e.Task.Status == "Completed" && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenAlreadyCompleted_PreservesOriginalCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var originalCompleted = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);
        var fixedNow = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            Status = TaskRecordStatus.Completed,
            CompletedAtUtc = originalCompleted
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskStatusCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTaskStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTaskStatusCommand(task.TaskId, "Completed"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.CompletedAtUtc.Should().Be(originalCompleted);
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenReopeningCompletedTask_ClearsCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            Status = TaskRecordStatus.Completed,
            CompletedAtUtc = fixedNow.AddHours(-2)
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskStatusCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTaskStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTaskStatusCommand(task.TaskId, "Paused"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateTaskStatusResult(task.TaskId, "Completed", "Paused", null, fixedNow));
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new UpdateTaskStatusCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateTaskStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTaskStatusCommand("TSK-999", "InProgress"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<TaskUpdatedEvent>(), Arg.Any<CancellationToken>());
    }
}
