using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;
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
/// Unit tests verifying context summary updates and timing-conflict detection in <see cref="UpdateWorkItemContextCommandHandler"/>.
/// </summary>
public class UpdateWorkItemContextCommandHandlerTests
{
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

        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            ContextSummary = "Old summary",
            UpdatedAtUtc = previousUpdated
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemContextCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateWorkItemContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new UpdateWorkItemContextCommand(task.WorkItemId, "  Updated synthesis [note #4]  ", previousUpdated),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateWorkItemContextResult(
            task.WorkItemId,
            "Updated synthesis [note #4]".Length,
            previousUpdated,
            fixedNow));

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemUpdatedEvent>(e => e.WorkItem.WorkItemId == task.WorkItemId && e.WorkItem.ContextSummary == "Updated synthesis [note #4]" && e.OccurredAtUtc == fixedNow),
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

        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            ContextSummary = "Current summary",
            UpdatedAtUtc = currentUpdated
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemContextCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateWorkItemContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new UpdateWorkItemContextCommand(task.WorkItemId, "Stale overwrite", staleTimestamp),
            CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.ConcurrencyConflict");
        result.Error.Type.Should().Be(ErrorType.Conflict);
        result.Error.Message.Should().Contain("2026-12-12T11:00:00.0000000Z");

        var persisted = await dbContext.WorkItems.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        persisted.ContextSummary.Should().Be("Current summary");
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemUpdatedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new UpdateWorkItemContextCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateWorkItemContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateWorkItemContextCommand("WRK-999", "New context"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_WhenExpectedTimestampIsNull_UpdatesContextLastWriteWins()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var task = new WorkItem { Title = "Task", Objective = "DoD", ContextSummary = "Initial" };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemContextCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateWorkItemContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateWorkItemContextCommand(task.WorkItemId, "Overwritten"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.ContextLength.Should().Be("Overwritten".Length);
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);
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

        var task = new WorkItem { Title = "Task", Objective = "DoD", UpdatedAtUtc = pgTruncated };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemContextCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateWorkItemContextCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new UpdateWorkItemContextCommand(task.WorkItemId, "Updated with sub-microsecond tolerance", dotNetTicks),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);
    }
}
