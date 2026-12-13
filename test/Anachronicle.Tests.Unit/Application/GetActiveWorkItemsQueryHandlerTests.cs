using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItems;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the query handling, status filtering, and sorting logic of <see cref="GetActiveWorkItemsQueryHandler"/>.
/// </summary>
public class GetActiveWorkItemsQueryHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenNoTasksExist_ReturnsEmptyList()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new GetActiveWorkItemsQueryHandler(dbContext, NullLogger<GetActiveWorkItemsQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithMixedStatuses_ReturnsOnlyActiveTasksAndExcludesCompleted()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var now = DateTimeOffset.UtcNow;

        var openTask = new WorkItem
        {
            Title = "Open Task",
            Objective = "Obj 1",
            Status = WorkItemStatus.Open,
            CreatedAtUtc = now.AddMinutes(-10),
            UpdatedAtUtc = now.AddMinutes(-10)
        };

        var inProgressTask = new WorkItem
        {
            Title = "In Progress Task",
            Objective = "Obj 2",
            Status = WorkItemStatus.InProgress,
            CreatedAtUtc = now.AddMinutes(-5),
            UpdatedAtUtc = now.AddMinutes(-5)
        };

        var pausedTask = new WorkItem
        {
            Title = "Paused Task",
            Objective = "Obj 3",
            Status = WorkItemStatus.Paused,
            CreatedAtUtc = now.AddMinutes(-2),
            UpdatedAtUtc = now.AddMinutes(-2)
        };

        var blockedTask = new WorkItem
        {
            Title = "Blocked Task",
            Objective = "Obj 4",
            Status = WorkItemStatus.Blocked,
            CreatedAtUtc = now.AddMinutes(-1),
            UpdatedAtUtc = now.AddMinutes(-1)
        };

        var completedTask = new WorkItem
        {
            Title = "Completed Task",
            Objective = "Obj 5",
            Status = WorkItemStatus.Completed,
            CreatedAtUtc = now.AddMinutes(-20),
            UpdatedAtUtc = now.AddMinutes(-15),
            CompletedAtUtc = now.AddMinutes(-15)
        };

        dbContext.WorkItems.AddRange(openTask, inProgressTask, pausedTask, blockedTask, completedTask);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsQueryHandler(dbContext, NullLogger<GetActiveWorkItemsQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(4);
        result.Value.Select(t => t.Title).Should().NotContain("Completed Task");
        result.Value.Select(t => t.Title).Should().Contain(["Open Task", "In Progress Task", "Paused Task", "Blocked Task"]);
    }

    [Fact]
    public async Task Handle_OrdersTasksByDescendingCreationDate()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var now = DateTimeOffset.UtcNow;

        var olderTask = new WorkItem
        {
            Title = "Older Task",
            Objective = "Obj 1",
            Status = WorkItemStatus.Open,
            CreatedAtUtc = now.AddHours(-2),
            UpdatedAtUtc = now.AddHours(-2)
        };

        var newerTask = new WorkItem
        {
            Title = "Newer Task",
            Objective = "Obj 2",
            Status = WorkItemStatus.Open,
            CreatedAtUtc = now.AddMinutes(-10),
            UpdatedAtUtc = now.AddMinutes(-10)
        };

        dbContext.WorkItems.AddRange(olderTask, newerTask);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsQueryHandler(dbContext, NullLogger<GetActiveWorkItemsQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Title.Should().Be("Newer Task");
        result.Value[1].Title.Should().Be("Older Task");
    }

    [Fact]
    public async Task Handle_OrdersTodosByIdAscending()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var now = DateTimeOffset.UtcNow;

        var task = new WorkItem
        {
            Title = "Task with unordered todos",
            Objective = "Order verification",
            Status = WorkItemStatus.Open,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        task.Todos.Add(new TodoItem { Id = 20, Description = "Second Step", CreatedAtUtc = now });
        task.Todos.Add(new TodoItem { Id = 10, Description = "First Step", CreatedAtUtc = now });
        task.Todos.Add(new TodoItem { Id = 30, Description = "Third Step", CreatedAtUtc = now });

        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsQueryHandler(dbContext, NullLogger<GetActiveWorkItemsQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle();
        var todos = result.Value[0].Todos;
        todos.Should().HaveCount(3);
        todos.Select(t => t.Description).Should().ContainInOrder("First Step", "Second Step", "Third Step");
    }

    [Fact]
    public async Task Handle_WhenIncludeCompletedIsTrue_ReturnsCompletedTasksAsWell()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        dbContext.WorkItems.AddRange(
            new WorkItem { Title = "Open Task", Objective = "DoD", Status = WorkItemStatus.Open },
            new WorkItem { Title = "Completed Task", Objective = "DoD", Status = WorkItemStatus.Completed, CompletedAtUtc = DateTimeOffset.UtcNow }
        );
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveWorkItemsQueryHandler(dbContext, NullLogger<GetActiveWorkItemsQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveWorkItemsQuery(IncludeCompleted: true), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value.Select(t => t.Status).Should().Contain([Anachronicle.Contracts.WorkItems.WorkItemStatus.Open, Anachronicle.Contracts.WorkItems.WorkItemStatus.Completed]);
    }
}
