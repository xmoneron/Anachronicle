using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying read-only retrieval, status coverage, relationships, and error handling of <see cref="GetTaskByIdQueryHandler"/>.
/// </summary>
public class GetTaskByIdQueryHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenTaskExists_ReturnsFullDetailWithoutMutatingStatus()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var created = DateTimeOffset.UtcNow.AddHours(-1);
        var updated = DateTimeOffset.UtcNow.AddMinutes(-10);

        var task = new TaskRecord
        {
            Title = "Fix OAuth redirect",
            Objective = "Resolve redirect loop on callback",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.Paused,
            ContextSummary = "## Investigation\nChecked `AuthController.cs`.",
            CreatedAtUtc = created,
            UpdatedAtUtc = updated
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskByIdQueryHandler(dbContext, NullLogger<GetTaskByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskByIdQuery(task.TaskId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TaskId.Should().Be(task.TaskId);
        result.Value.Title.Should().Be("Fix OAuth redirect");
        result.Value.Objective.Should().Be("Resolve redirect loop on callback");
        result.Value.Type.Should().Be("Development");
        result.Value.Status.Should().Be("Paused");
        result.Value.ContextSummary.Should().Be("## Investigation\nChecked `AuthController.cs`.");
        result.Value.CreatedAtUtc.Should().Be(created);
        result.Value.UpdatedAtUtc.Should().Be(updated);
        result.Value.CompletedAtUtc.Should().BeNull();

        // Verify strictly read-only: persisted status did not change
        var reloaded = await dbContext.Tasks.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        reloaded.Status.Should().Be(TaskRecordStatus.Paused);
    }

    [Fact]
    public async Task Handle_WhenTaskIsCompleted_ReturnsDetailWithCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var completedAt = DateTimeOffset.UtcNow.AddMinutes(-30);

        var task = new TaskRecord
        {
            Title = "Completed Feature",
            Objective = "Shipped to prod",
            Status = TaskRecordStatus.Completed,
            ContextSummary = "Final notes for PR description.",
            CompletedAtUtc = completedAt
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskByIdQueryHandler(dbContext, NullLogger<GetTaskByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskByIdQuery(task.TaskId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Completed");
        result.Value.CompletedAtUtc.Should().Be(completedAt);
        result.Value.ContextSummary.Should().Be("Final notes for PR description.");
    }

    [Theory]
    [InlineData("TSK-{0}")]
    [InlineData("tsk-{0}")]
    [InlineData("#{0}")]
    [InlineData("{0}")]
    public async Task Handle_AcceptsNumericAndTskPrefixedIdentifiers(string format)
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var task = new TaskRecord { Title = "Flexible ID Task", Objective = "Test parsing" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskByIdQueryHandler(dbContext, NullLogger<GetTaskByIdQueryHandler>.Instance);
        var queryId = string.Format(format, task.Id);

        // Act
        var result = await handler.Handle(new GetTaskByIdQuery(queryId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TaskId.Should().Be($"TSK-{task.Id}");
    }

    [Fact]
    public async Task Handle_IncludesOrderedTodosParentReferenceAndSubTasks()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var parent = new TaskRecord
        {
            Title = "Epic Parent",
            Objective = "Parent DoD",
            Status = TaskRecordStatus.InProgress
        };
        dbContext.Tasks.Add(parent);
        await dbContext.SaveChangesAsync();

        var task = new TaskRecord
        {
            Title = "Main Task",
            Objective = "Main DoD",
            Status = TaskRecordStatus.Open,
            ParentTaskId = parent.Id,
            Todos =
            [
                new TodoItem { Description = "Third", OrderIndex = 2, IsCompleted = false },
                new TodoItem { Description = "First", OrderIndex = 0, IsCompleted = true },
                new TodoItem { Description = "Second", OrderIndex = 1, IsCompleted = false }
            ]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var subTask1 = new TaskRecord
        {
            Title = "Sub-task A",
            Objective = "Sub A DoD",
            Status = TaskRecordStatus.Completed,
            ParentTaskId = task.Id
        };
        var subTask2 = new TaskRecord
        {
            Title = "Sub-task B",
            Objective = "Sub B DoD",
            Status = TaskRecordStatus.Blocked,
            ParentTaskId = task.Id
        };
        dbContext.Tasks.AddRange(subTask1, subTask2);
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskByIdQueryHandler(dbContext, NullLogger<GetTaskByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskByIdQuery(task.TaskId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.ParentTask.Should().NotBeNull();
        result.Value.ParentTask!.TaskId.Should().Be(parent.TaskId);
        result.Value.ParentTask.Title.Should().Be("Epic Parent");
        result.Value.ParentTask.Status.Should().Be("InProgress");

        result.Value.Todos.Select(t => t.Description).Should().ContainInOrder("First", "Second", "Third");

        result.Value.SubTasks.Should().HaveCount(2);
        result.Value.SubTasks.Select(st => st.Title).Should().ContainInOrder("Sub-task A", "Sub-task B");
        result.Value.SubTasks[0].Status.Should().Be("Completed");
        result.Value.SubTasks[1].Status.Should().Be("Blocked");
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsNotFoundError()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new GetTaskByIdQueryHandler(dbContext, NullLogger<GetTaskByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskByIdQuery("TSK-999"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_WhenTaskHasNotes_ProjectsNotesCount()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var task = new TaskRecord
        {
            Title = "Task with notes",
            Objective = "Verify NotesCount projection",
            Notes =
            [
                new TaskNote { Content = "First note", Author = "Agent" },
                new TaskNote { Content = "Second note", Author = "Developer" }
            ]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskByIdQueryHandler(dbContext, NullLogger<GetTaskByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskByIdQuery(task.TaskId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.NotesCount.Should().Be(2);
    }
}
