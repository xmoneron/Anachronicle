using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;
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
/// Unit tests verifying lifecycle status transitions and <c>CompletedAtUtc</c> invariants in <see cref="UpdateWorkItemStatusCommandHandler"/>.
/// </summary>
public class UpdateWorkItemStatusCommandHandlerTests
{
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
        var task = new WorkItem { Title = "Task", Objective = "DoD", Status = WorkItemStatus.InProgress };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemStatusCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateWorkItemStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateWorkItemStatusCommand(task.WorkItemId, "completed"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateWorkItemStatusResult(task.WorkItemId, "InProgress", "Completed", fixedNow, fixedNow));

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemUpdatedEvent>(e => e.WorkItem.WorkItemId == task.WorkItemId && e.WorkItem.Status == Anachronicle.Contracts.WorkItems.WorkItemStatus.Completed && e.OccurredAtUtc == fixedNow),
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
        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            Status = WorkItemStatus.Completed,
            CompletedAtUtc = originalCompleted
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemStatusCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateWorkItemStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateWorkItemStatusCommand(task.WorkItemId, "Completed"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.CompletedAtUtc.Should().Be(originalCompleted);
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);
    }

    [Fact]
    public async Task Handle_WhenReopeningCompletedTask_ClearsCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var task = new WorkItem
        {
            Title = "Task",
            Objective = "DoD",
            Status = WorkItemStatus.Completed,
            CompletedAtUtc = fixedNow.AddHours(-2)
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new UpdateWorkItemStatusCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<UpdateWorkItemStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateWorkItemStatusCommand(task.WorkItemId, "Paused"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UpdateWorkItemStatusResult(task.WorkItemId, "Completed", "Paused", null, fixedNow));
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new UpdateWorkItemStatusCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<UpdateWorkItemStatusCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new UpdateWorkItemStatusCommand("WRK-999", "InProgress"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemUpdatedEvent>(), Arg.Any<CancellationToken>());
    }
}
