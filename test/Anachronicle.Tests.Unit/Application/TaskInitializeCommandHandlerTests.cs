using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying the command execution and persistence logic of <see cref="TaskInitializeCommandHandler"/>.
/// </summary>
public class TaskInitializeCommandHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WithoutTodos_PersistsTaskAndReturnsSuccessResult()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new TaskInitializeCommandHandler(dbContext);
        var command = new TaskInitializeCommand(
            Title: "Unit test task",
            Objective: "Verify handler persistence",
            Type: "Development",
            Context: "Unit context");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TaskId.Should().StartWith("TSK-");
        result.Value.Title.Should().Be("Unit test task");
        result.Value.Type.Should().Be("Development");
        result.Value.Status.Should().Be("Open");
        result.Value.TodoCount.Should().Be(0);

        var savedTask = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Title == "Unit test task");
        savedTask.Should().NotBeNull();
        savedTask!.Objective.Should().Be("Verify handler persistence");
        savedTask.ContextSummary.Should().Be("Unit context");
    }

    [Fact]
    public async Task Handle_WithTodos_PersistsOrderedTodos()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new TaskInitializeCommandHandler(dbContext);
        var command = new TaskInitializeCommand(
            Title: "Task with checklist",
            Objective: "Verify todos",
            InitialTodos: ["Step A", "Step B"]);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TodoCount.Should().Be(2);

        var savedTask = await dbContext.Tasks.Include(t => t.Todos).FirstOrDefaultAsync(t => t.Title == "Task with checklist");
        savedTask.Should().NotBeNull();
        savedTask!.Todos.Should().HaveCount(2);
        savedTask.Todos.Select(t => t.Description).Should().ContainInOrder("Step A", "Step B");
        savedTask.Todos.Select(t => t.OrderIndex).Should().ContainInOrder(0, 1);
    }

    [Fact]
    public async Task Handle_WithExistingParentTaskId_LinksParent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var parentTask = new TaskRecord
        {
            Title = "Parent Epic",
            Objective = "Epic objective",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.Tasks.Add(parentTask);
        await dbContext.SaveChangesAsync();

        var handler = new TaskInitializeCommandHandler(dbContext);
        var command = new TaskInitializeCommand(
            Title: "Subtask",
            Objective: "Subtask objective",
            ParentTaskId: parentTask.TaskId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var savedChild = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Title == "Subtask");
        savedChild.Should().NotBeNull();
        savedChild!.ParentTaskId.Should().Be(parentTask.Id);
    }

    [Fact]
    public async Task Handle_WithNonExistentParentTaskId_ReturnsNotFoundError()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new TaskInitializeCommandHandler(dbContext);
        var command = new TaskInitializeCommand(
            Title: "Orphan",
            Objective: "Orphan objective",
            ParentTaskId: "TSK-9999");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
        result.Error!.Code.Should().Be("Task.ParentNotFound");
    }
}
