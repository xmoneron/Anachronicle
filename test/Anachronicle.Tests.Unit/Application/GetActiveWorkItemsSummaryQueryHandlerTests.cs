using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying query handling, SQL projection, status filtering, and ordering of <see cref="GetActiveWorkItemsSummaryQueryHandler"/>.
/// </summary>
public class GetActiveWorkItemsSummaryQueryHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenNoActiveTasksExist_ReturnsEmptyList()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        dbContext.WorkItems.Add(new WorkItem
        {
            Title = "Completed Task",
            Objective = "Done",
            Status = WorkItemStatus.Completed,
            CompletedAtUtc = DateTimeOffset.UtcNow
        });
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsSummaryQueryHandler(
            dbContext,
            NullLogger<GetActiveWorkItemsSummaryQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsSummaryQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_FiltersOutCompletedTasks_AndIncludesOpenInProgressPausedBlocked()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var now = DateTimeOffset.UtcNow;

        dbContext.WorkItems.AddRange(
            new WorkItem { Title = "Open Task", Objective = "DoD", Status = WorkItemStatus.Open, UpdatedAtUtc = now },
            new WorkItem { Title = "InProgress Task", Objective = "DoD", Status = WorkItemStatus.InProgress, UpdatedAtUtc = now },
            new WorkItem { Title = "Paused Task", Objective = "DoD", Status = WorkItemStatus.Paused, UpdatedAtUtc = now },
            new WorkItem { Title = "Blocked Task", Objective = "DoD", Status = WorkItemStatus.Blocked, UpdatedAtUtc = now },
            new WorkItem { Title = "Completed Task", Objective = "DoD", Status = WorkItemStatus.Completed, UpdatedAtUtc = now, CompletedAtUtc = now }
        );
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsSummaryQueryHandler(
            dbContext,
            NullLogger<GetActiveWorkItemsSummaryQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsSummaryQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(4);
        result.Value.Select(t => t.Status).Should().BeEquivalentTo(["Open", "InProgress", "Paused", "Blocked"]);
    }

    [Fact]
    public async Task Handle_ProjectsTodoCountsAndParentWorkItemId_OrderedByUpdatedAtDesc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var older = DateTimeOffset.UtcNow.AddHours(-2);
        var newer = DateTimeOffset.UtcNow.AddMinutes(-5);

        var parent = new WorkItem
        {
            Title = "Parent Task",
            Objective = "Parent DoD",
            Type = WorkItemType.Analysis,
            Status = WorkItemStatus.InProgress,
            UpdatedAtUtc = older,
            Todos =
            [
                new TodoItem { Description = "Done step", IsCompleted = true },
                new TodoItem { Description = "Pending step", IsCompleted = false }
            ]
        };
        dbContext.WorkItems.Add(parent);
        await dbContext.SaveChangesAsync();

        var child = new WorkItem
        {
            Title = "Child Task",
            Objective = "Child DoD",
            Type = WorkItemType.Development,
            Status = WorkItemStatus.Open,
            ParentWorkItemId = parent.Id,
            UpdatedAtUtc = newer,
            Todos =
            [
                new TodoItem { Description = "Step 1", IsCompleted = true },
                new TodoItem { Description = "Step 2", IsCompleted = true },
                new TodoItem { Description = "Step 3", IsCompleted = false }
            ]
        };
        dbContext.WorkItems.Add(child);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsSummaryQueryHandler(
            dbContext,
            NullLogger<GetActiveWorkItemsSummaryQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsSummaryQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);

        // Ordered by UpdatedAtUtc descending: child first, then parent
        var first = result.Value[0];
        first.WorkItemId.Should().Be($"WRK-{child.Id}");
        first.Title.Should().Be("Child Task");
        first.Type.Should().Be("Development");
        first.Status.Should().Be("Open");
        first.CompletedTodosCount.Should().Be(2);
        first.TotalTodosCount.Should().Be(3);
        first.ParentWorkItemId.Should().Be($"WRK-{parent.Id}");
        first.UpdatedAtUtc.Should().Be(newer);

        var second = result.Value[1];
        second.WorkItemId.Should().Be($"WRK-{parent.Id}");
        second.CompletedTodosCount.Should().Be(1);
        second.TotalTodosCount.Should().Be(2);
        second.ParentWorkItemId.Should().BeNull();
    }
}
