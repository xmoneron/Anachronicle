using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;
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
/// Unit tests verifying context summary updates and timing-conflict detection in <see cref="UpdateTaskContextCommandHandler"/>.
/// </summary>
public class UpdateTaskContextCommandHandlerTests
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
    public async Task Handle_WhenExpectedTimestampMatches_UpdatesContextAndPublishesEvent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var previousUpdated = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var fixedNow = new DateTimeOffset(2026, 12, 12, 10, 30, 0, TimeSpan.Zero);

        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            ContextSummary = "Old summary",
            UpdatedAtUtc = previousUpdated
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskContextCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTaskContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new UpdateTaskContextCommand(task.TaskId, "  Updated synthesis [note #4]  ", previousUpdated),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateTaskContextResult(
            task.TaskId,
            "Updated synthesis [note #4]".Length,
            previousUpdated,
            fixedNow));

        await publisher.Received(1).Publish(
            Arg.Is<TaskUpdatedEvent>(e => e.Task.TaskId == task.TaskId && e.Task.ContextSummary == "Updated synthesis [note #4]" && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenExpectedTimestampMismatches_ReturnsConflictWithoutMutating()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var currentUpdated = new DateTimeOffset(2026, 12, 12, 11, 0, 0, TimeSpan.Zero);
        var staleTimestamp = currentUpdated.AddMinutes(-5);

        var task = new TaskRecord
        {
            Title = "Task",
            Objective = "DoD",
            ContextSummary = "Current summary",
            UpdatedAtUtc = currentUpdated
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskContextCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateTaskContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new UpdateTaskContextCommand(task.TaskId, "Stale overwrite", staleTimestamp),
            CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.ConcurrencyConflict");
        result.Error.Type.Should().Be(ErrorType.Conflict);
        result.Error.Message.Should().Contain("2026-12-12T11:00:00.0000000Z");

        var persisted = await dbContext.Tasks.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        persisted.ContextSummary.Should().Be("Current summary");
        await publisher.DidNotReceive().Publish(Arg.Any<TaskUpdatedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new UpdateTaskContextCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateTaskContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTaskContextCommand("TSK-999", "New context"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_WhenExpectedTimestampIsNull_UpdatesContextLastWriteWins()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD", ContextSummary = "Initial" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskContextCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTaskContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateTaskContextCommand(task.TaskId, "Overwritten"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.ContextLength.Should().Be("Overwritten".Length);
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenTimestampDiffersOnlyInSubMicrosecondTicks_SucceedsWithoutFalseConflict()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var pgTruncated = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero).AddTicks(123_456 * 10);
        var dotNetTicks = pgTruncated.AddTicks(7);
        var fixedNow = new DateTimeOffset(2026, 12, 12, 10, 5, 0, TimeSpan.Zero);

        var task = new TaskRecord { Title = "Task", Objective = "DoD", UpdatedAtUtc = pgTruncated };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateTaskContextCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<UpdateTaskContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new UpdateTaskContextCommand(task.TaskId, "Updated with sub-microsecond tolerance", dotNetTicks),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);
    }
}
