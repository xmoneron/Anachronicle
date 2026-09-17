using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Anachronicle.Tests.Integration.Persistence;

/// <summary>
/// Integration tests verifying PostgreSQL schema migrations, entity persistence, cascade deletion, and hierarchies via Testcontainers.
/// </summary>
public class PostgreSqlPersistenceIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="PostgreSqlPersistenceIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL container.</param>
    public PostgreSqlPersistenceIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _ = _factory.CreateClient();
    }

    private AnachronicleDbContext CreateContext()
    {
        var scope = _factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
    }

    [Fact]
    public async Task MigrateAsync_AppliesAllMigrationsSuccessfully()
    {
        // Arrange
        await using var context = CreateContext();

        // Act
        var act = async () => await context.Database.MigrateAsync();

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SaveTaskRecord_WithTodos_PersistsAndLoadsCorrectly()
    {
        // Arrange
        await using (var context = CreateContext())
        {
            var task = new TaskRecord
            {
                Title = "Implement PostgreSQL persistence",
                Objective = "Ensure entities are saved to PostgreSQL",
                Type = TaskRecordType.Development,
                Status = TaskRecordStatus.InProgress,
                ContextSummary = "Relevant files: AnachronicleDbContext.cs",
                Todos =
                [
                    new() { Description = "Create entities", OrderIndex = 0, IsCompleted = true },
                    new() { Description = "Add tests", OrderIndex = 1, IsCompleted = false }
                ]
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();
        }

        // Act & Assert
        await using (var context = CreateContext())
        {
            var savedTask = await context.Tasks
                .Include(t => t.Todos)
                .FirstOrDefaultAsync(t => t.Title == "Implement PostgreSQL persistence");

            savedTask.Should().NotBeNull();
            savedTask!.Id.Should().BeGreaterThan(0);
            savedTask.TaskId.Should().Be($"TSK-{savedTask.Id}");
            savedTask.Type.Should().Be(TaskRecordType.Development);
            savedTask.Status.Should().Be(TaskRecordStatus.InProgress);
            savedTask.Todos.Should().HaveCount(2);
            savedTask.Todos.Should().ContainSingle(td => td.Description == "Create entities" && td.IsCompleted);
            savedTask.Todos.Should().ContainSingle(td => td.Description == "Add tests" && !td.IsCompleted);
        }
    }

    [Fact]
    public async Task DeleteTaskRecord_CascadesDeleteToTodos()
    {
        // Arrange
        int taskId;
        await using (var context = CreateContext())
        {
            var task = new TaskRecord
            {
                Title = "Task to delete",
                Objective = "Verify cascade delete in PostgreSQL",
                Todos =
                [
                    new() { Description = "Todo 1", OrderIndex = 0 },
                    new() { Description = "Todo 2", OrderIndex = 1 }
                ]
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();
            taskId = task.Id;
        }

        // Act
        await using (var context = CreateContext())
        {
            var task = await context.Tasks.FindAsync(taskId);
            task.Should().NotBeNull();
            context.Tasks.Remove(task!);
            await context.SaveChangesAsync();
        }

        // Assert
        await using (var context = CreateContext())
        {
            var remainingTodos = await context.TodoItems.Where(td => td.TaskRecordId == taskId).ToListAsync();
            remainingTodos.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task ParentChildTask_MaintainsHierarchicalRelationship()
    {
        // Arrange
        int parentId;
        int childId;

        await using (var context = CreateContext())
        {
            var parent = new TaskRecord
            {
                Title = "Parent Task",
                Objective = "Super-task in PostgreSQL"
            };
            context.Tasks.Add(parent);
            await context.SaveChangesAsync();
            parentId = parent.Id;

            var child = new TaskRecord
            {
                Title = "Child Task",
                Objective = "Sub-task in PostgreSQL",
                ParentTaskId = parentId
            };
            context.Tasks.Add(child);
            await context.SaveChangesAsync();
            childId = child.Id;
        }

        // Act & Assert
        await using (var context = CreateContext())
        {
            var parentWithSubtasks = await context.Tasks
                .Include(t => t.SubTasks)
                .FirstOrDefaultAsync(t => t.Id == parentId);

            parentWithSubtasks.Should().NotBeNull();
            parentWithSubtasks!.SubTasks.Should().ContainSingle(c => c.Id == childId);

            var childWithParent = await context.Tasks
                .Include(t => t.ParentTask)
                .FirstOrDefaultAsync(t => t.Id == childId);

            childWithParent.Should().NotBeNull();
            childWithParent!.ParentTask.Should().NotBeNull();
            childWithParent.ParentTask!.Id.Should().Be(parentId);
        }
    }
}
