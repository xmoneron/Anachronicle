using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the query handling, status filtering, and sorting logic of <see cref="GetActiveTasksQueryHandler"/>.
/// </summary>
public class GetActiveTasksQueryHandlerTests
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
        var handler = new GetActiveTasksQueryHandler(dbContext, NullLogger<GetActiveTasksQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksQuery(), CancellationToken.None);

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

        var openTask = new TaskRecord
        {
            Title = "Open Task",
            Objective = "Obj 1",
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = now.AddMinutes(-10),
            UpdatedAtUtc = now.AddMinutes(-10)
        };

        var inProgressTask = new TaskRecord
        {
            Title = "In Progress Task",
            Objective = "Obj 2",
            Status = TaskRecordStatus.InProgress,
            CreatedAtUtc = now.AddMinutes(-5),
            UpdatedAtUtc = now.AddMinutes(-5)
        };

        var pausedTask = new TaskRecord
        {
            Title = "Paused Task",
            Objective = "Obj 3",
            Status = TaskRecordStatus.Paused,
            CreatedAtUtc = now.AddMinutes(-2),
            UpdatedAtUtc = now.AddMinutes(-2)
        };

        var blockedTask = new TaskRecord
        {
            Title = "Blocked Task",
            Objective = "Obj 4",
            Status = TaskRecordStatus.Blocked,
            CreatedAtUtc = now.AddMinutes(-1),
            UpdatedAtUtc = now.AddMinutes(-1)
        };

        var completedTask = new TaskRecord
        {
            Title = "Completed Task",
            Objective = "Obj 5",
            Status = TaskRecordStatus.Completed,
            CreatedAtUtc = now.AddMinutes(-20),
            UpdatedAtUtc = now.AddMinutes(-15),
            CompletedAtUtc = now.AddMinutes(-15)
        };

        dbContext.Tasks.AddRange(openTask, inProgressTask, pausedTask, blockedTask, completedTask);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksQueryHandler(dbContext, NullLogger<GetActiveTasksQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksQuery(), CancellationToken.None);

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

        var olderTask = new TaskRecord
        {
            Title = "Older Task",
            Objective = "Obj 1",
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = now.AddHours(-2),
            UpdatedAtUtc = now.AddHours(-2)
        };

        var newerTask = new TaskRecord
        {
            Title = "Newer Task",
            Objective = "Obj 2",
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = now.AddMinutes(-10),
            UpdatedAtUtc = now.AddMinutes(-10)
        };

        dbContext.Tasks.AddRange(olderTask, newerTask);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksQueryHandler(dbContext, NullLogger<GetActiveTasksQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Title.Should().Be("Newer Task");
        result.Value[1].Title.Should().Be("Older Task");
    }

    [Fact]
    public async Task Handle_OrdersTodosByOrderIndexAscending()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var now = DateTimeOffset.UtcNow;

        var task = new TaskRecord
        {
            Title = "Task with unordered todos",
            Objective = "Order verification",
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        task.Todos.Add(new TodoItem { Description = "Second Step", OrderIndex = 1, CreatedAtUtc = now });
        task.Todos.Add(new TodoItem { Description = "First Step", OrderIndex = 0, CreatedAtUtc = now });
        task.Todos.Add(new TodoItem { Description = "Third Step", OrderIndex = 2, CreatedAtUtc = now });

        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksQueryHandler(dbContext, NullLogger<GetActiveTasksQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksQuery(), CancellationToken.None);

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
        dbContext.Tasks.AddRange(
            new TaskRecord { Title = "Open Task", Objective = "DoD", Status = TaskRecordStatus.Open },
            new TaskRecord { Title = "Completed Task", Objective = "DoD", Status = TaskRecordStatus.Completed, CompletedAtUtc = DateTimeOffset.UtcNow }
        );
        await dbContext.SaveChangesAsync();

        var handler = new GetActiveTasksQueryHandler(dbContext, NullLogger<GetActiveTasksQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetActiveTasksQuery(IncludeCompleted: true), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value.Select(t => t.Status).Should().Contain(["Open", "Completed"]);
    }
}
