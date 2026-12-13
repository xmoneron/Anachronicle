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
    public async Task SaveWorkItem_WithTodos_PersistsAndLoadsCorrectly()
    {
        // Arrange
        await using (var context = CreateContext())
        {
            var task = new WorkItem
            {
                Title = "Implement PostgreSQL persistence",
                Objective = "Ensure entities are saved to PostgreSQL",
                Type = WorkItemType.Development,
                Status = WorkItemStatus.InProgress,
                ContextSummary = "Relevant files: AnachronicleDbContext.cs",
                Todos =
                [
                    new() { Description = "Create entities", IsCompleted = true },
                    new() { Description = "Add tests", IsCompleted = false }
                ]
            };

            context.WorkItems.Add(task);
            await context.SaveChangesAsync();
        }

        // Act & Assert
        await using (var context = CreateContext())
        {
            var savedTask = await context.WorkItems
                .Include(t => t.Todos)
                .FirstOrDefaultAsync(t => t.Title == "Implement PostgreSQL persistence");

            savedTask.Should().NotBeNull();
            savedTask!.Id.Should().BeGreaterThan(0);
            savedTask.WorkItemId.Should().Be($"WRK-{savedTask.Id}");
            savedTask.Type.Should().Be(WorkItemType.Development);
            savedTask.Status.Should().Be(WorkItemStatus.InProgress);
            savedTask.Todos.Should().HaveCount(2);
            savedTask.Todos.Should().ContainSingle(td => td.Description == "Create entities" && td.IsCompleted);
            savedTask.Todos.Should().ContainSingle(td => td.Description == "Add tests" && !td.IsCompleted);
        }
    }

    [Fact]
    public async Task DeleteWorkItem_CascadesDeleteToTodos()
    {
        // Arrange
        int taskId;
        await using (var context = CreateContext())
        {
            var task = new WorkItem
            {
                Title = "Task to delete",
                Objective = "Verify cascade delete in PostgreSQL",
                Todos =
                [
                    new() { Description = "Todo 1" },
                    new() { Description = "Todo 2" }
                ]
            };

            context.WorkItems.Add(task);
            await context.SaveChangesAsync();
            taskId = task.Id;
        }

        // Act
        await using (var context = CreateContext())
        {
            var task = await context.WorkItems.FindAsync(taskId);
            task.Should().NotBeNull();
            context.WorkItems.Remove(task!);
            await context.SaveChangesAsync();
        }

        // Assert
        await using (var context = CreateContext())
        {
            var remainingTodos = await context.TodoItems.Where(td => td.WorkItemId == taskId).ToListAsync();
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
            var parent = new WorkItem
            {
                Title = "Parent Task",
                Objective = "Super-task in PostgreSQL"
            };
            context.WorkItems.Add(parent);
            await context.SaveChangesAsync();
            parentId = parent.Id;

            var child = new WorkItem
            {
                Title = "Child Task",
                Objective = "Sub-task in PostgreSQL",
                ParentWorkItemId = parentId
            };
            context.WorkItems.Add(child);
            await context.SaveChangesAsync();
            childId = child.Id;
        }

        // Act & Assert
        await using (var context = CreateContext())
        {
            var parentWithSubtasks = await context.WorkItems
                .Include(t => t.SubWorkItems)
                .FirstOrDefaultAsync(t => t.Id == parentId);

            parentWithSubtasks.Should().NotBeNull();
            parentWithSubtasks!.SubWorkItems.Should().ContainSingle(c => c.Id == childId);

            var childWithParent = await context.WorkItems
                .Include(t => t.ParentWorkItem)
                .FirstOrDefaultAsync(t => t.Id == childId);

            childWithParent.Should().NotBeNull();
            childWithParent!.ParentWorkItem.Should().NotBeNull();
            childWithParent.ParentWorkItem!.Id.Should().Be(parentId);
        }
    }
}
