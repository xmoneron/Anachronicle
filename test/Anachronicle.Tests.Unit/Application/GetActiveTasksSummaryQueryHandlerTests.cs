using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying query handling, SQL projection, status filtering, and ordering of <see cref="GetActiveTasksSummaryQueryHandler"/>.
/// </summary>
public class GetActiveTasksSummaryQueryHandlerTests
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
        dbContext.Tasks.Add(new TaskRecord
        {
            Title = "Completed Task",
            Objective = "Done",
            Status = TaskRecordStatus.Completed,
            CompletedAtUtc = DateTimeOffset.UtcNow
        });
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksSummaryQueryHandler(
            dbContext,
            NullLogger<GetActiveTasksSummaryQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksSummaryQuery(), CancellationToken.None);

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

        dbContext.Tasks.AddRange(
            new TaskRecord { Title = "Open Task", Objective = "DoD", Status = TaskRecordStatus.Open, UpdatedAtUtc = now },
            new TaskRecord { Title = "InProgress Task", Objective = "DoD", Status = TaskRecordStatus.InProgress, UpdatedAtUtc = now },
            new TaskRecord { Title = "Paused Task", Objective = "DoD", Status = TaskRecordStatus.Paused, UpdatedAtUtc = now },
            new TaskRecord { Title = "Blocked Task", Objective = "DoD", Status = TaskRecordStatus.Blocked, UpdatedAtUtc = now },
            new TaskRecord { Title = "Completed Task", Objective = "DoD", Status = TaskRecordStatus.Completed, UpdatedAtUtc = now, CompletedAtUtc = now }
        );
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksSummaryQueryHandler(
            dbContext,
            NullLogger<GetActiveTasksSummaryQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksSummaryQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(4);
        result.Value.Select(t => t.Status).Should().BeEquivalentTo(["Open", "InProgress", "Paused", "Blocked"]);
    }

    [Fact]
    public async Task Handle_ProjectsTodoCountsAndParentTaskId_OrderedByUpdatedAtDesc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var older = DateTimeOffset.UtcNow.AddHours(-2);
        var newer = DateTimeOffset.UtcNow.AddMinutes(-5);

        var parent = new TaskRecord
        {
            Title = "Parent Task",
            Objective = "Parent DoD",
            Type = TaskRecordType.Analysis,
            Status = TaskRecordStatus.InProgress,
            UpdatedAtUtc = older,
            Todos =
            [
                new TodoItem { Description = "Done step", OrderIndex = 0, IsCompleted = true },
                new TodoItem { Description = "Pending step", OrderIndex = 1, IsCompleted = false }
            ]
        };
        dbContext.Tasks.Add(parent);
        await dbContext.SaveChangesAsync();

        var child = new TaskRecord
        {
            Title = "Child Task",
            Objective = "Child DoD",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.Open,
            ParentTaskId = parent.Id,
            UpdatedAtUtc = newer,
            Todos =
            [
                new TodoItem { Description = "Step 1", OrderIndex = 0, IsCompleted = true },
                new TodoItem { Description = "Step 2", OrderIndex = 1, IsCompleted = true },
                new TodoItem { Description = "Step 3", OrderIndex = 2, IsCompleted = false }
            ]
        };
        dbContext.Tasks.Add(child);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksSummaryQueryHandler(
            dbContext,
            NullLogger<GetActiveTasksSummaryQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksSummaryQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);

        // Ordered by UpdatedAtUtc descending: child first, then parent
        var first = result.Value[0];
        first.TaskId.Should().Be($"TSK-{child.Id}");
        first.Title.Should().Be("Child Task");
        first.Type.Should().Be("Development");
        first.Status.Should().Be("Open");
        first.CompletedTodosCount.Should().Be(2);
        first.TotalTodosCount.Should().Be(3);
        first.ParentTaskId.Should().Be($"TSK-{parent.Id}");
        first.UpdatedAtUtc.Should().Be(newer);

        var second = result.Value[1];
        second.TaskId.Should().Be($"TSK-{parent.Id}");
        second.CompletedTodosCount.Should().Be(1);
        second.TotalTodosCount.Should().Be(2);
        second.ParentTaskId.Should().BeNull();
    }
}
