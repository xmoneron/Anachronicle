using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying read-only retrieval, status coverage, relationships, and error handling of <see cref="GetWorkItemByIdQueryHandler"/>.
/// </summary>
public class GetWorkItemByIdQueryHandlerTests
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

        var task = new WorkItem
        {
            Title = "Fix OAuth redirect",
            Objective = "Resolve redirect loop on callback",
            Type = WorkItemType.Development,
            Status = WorkItemStatus.Paused,
            ContextSummary = "## Investigation\nChecked `AuthController.cs`.",
            CreatedAtUtc = created,
            UpdatedAtUtc = updated
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetWorkItemByIdQueryHandler(dbContext, NullLogger<GetWorkItemByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetWorkItemByIdQuery(task.WorkItemId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.WorkItemId.Should().Be(task.WorkItemId);
        result.Value.Title.Should().Be("Fix OAuth redirect");
        result.Value.Objective.Should().Be("Resolve redirect loop on callback");
        result.Value.Type.Should().Be(Anachronicle.Contracts.WorkItems.WorkItemType.Development);
        result.Value.Status.Should().Be(Anachronicle.Contracts.WorkItems.WorkItemStatus.Paused);
        result.Value.ContextSummary.Should().Be("## Investigation\nChecked `AuthController.cs`.");
        result.Value.CreatedAtUtc.Should().Be(created);
        result.Value.UpdatedAtUtc.Should().Be(updated);
        result.Value.CompletedAtUtc.Should().BeNull();

        // Verify strictly read-only: persisted status did not change
        var reloaded = await dbContext.WorkItems.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        reloaded.Status.Should().Be(WorkItemStatus.Paused);
    }

    [Fact]
    public async Task Handle_WhenTaskIsCompleted_ReturnsDetailWithCompletedAtUtc()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var completedAt = DateTimeOffset.UtcNow.AddMinutes(-30);

        var task = new WorkItem
        {
            Title = "Completed Feature",
            Objective = "Shipped to prod",
            Status = WorkItemStatus.Completed,
            ContextSummary = "Final notes for PR description.",
            CompletedAtUtc = completedAt
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetWorkItemByIdQueryHandler(dbContext, NullLogger<GetWorkItemByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetWorkItemByIdQuery(task.WorkItemId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(Anachronicle.Contracts.WorkItems.WorkItemStatus.Completed);
        result.Value.CompletedAtUtc.Should().Be(completedAt);
        result.Value.ContextSummary.Should().Be("Final notes for PR description.");
    }

    [Theory]
    [InlineData("WRK-{0}")]
    [InlineData("wrk-{0}")]
    [InlineData("#{0}")]
    [InlineData("{0}")]
    public async Task Handle_AcceptsNumericAndTskPrefixedIdentifiers(string format)
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var task = new WorkItem { Title = "Flexible ID Task", Objective = "Test parsing" };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetWorkItemByIdQueryHandler(dbContext, NullLogger<GetWorkItemByIdQueryHandler>.Instance);
        var queryId = string.Format(format, task.Id);

        // Act
        var result = await handler.Handle(new GetWorkItemByIdQuery(queryId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.WorkItemId.Should().Be($"WRK-{task.Id}");
    }

    [Fact]
    public async Task Handle_IncludesOrderedTodosParentReferenceAndSubWorkItems()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var parent = new WorkItem
        {
            Title = "Epic Parent",
            Objective = "Parent DoD",
            Status = WorkItemStatus.InProgress
        };
        dbContext.WorkItems.Add(parent);
        await dbContext.SaveChangesAsync();

        var task = new WorkItem
        {
            Title = "Main Task",
            Objective = "Main DoD",
            Status = WorkItemStatus.Open,
            ParentWorkItemId = parent.Id,
            Todos =
            [
                new TodoItem { Id = 30, Description = "Third", IsCompleted = false },
                new TodoItem { Id = 10, Description = "First", IsCompleted = true },
                new TodoItem { Id = 20, Description = "Second", IsCompleted = false }
            ]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var subTask1 = new WorkItem
        {
            Title = "Sub-task A",
            Objective = "Sub A DoD",
            Status = WorkItemStatus.Completed,
            ParentWorkItemId = task.Id
        };
        var subTask2 = new WorkItem
        {
            Title = "Sub-task B",
            Objective = "Sub B DoD",
            Status = WorkItemStatus.Blocked,
            ParentWorkItemId = task.Id
        };
        dbContext.WorkItems.AddRange(subTask1, subTask2);
        await dbContext.SaveChangesAsync();

        var handler = new GetWorkItemByIdQueryHandler(dbContext, NullLogger<GetWorkItemByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetWorkItemByIdQuery(task.WorkItemId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.ParentWorkItem.Should().NotBeNull();
        result.Value.ParentWorkItem!.WorkItemId.Should().Be(parent.WorkItemId);
        result.Value.ParentWorkItem.Title.Should().Be("Epic Parent");
        result.Value.ParentWorkItem.Status.Should().Be(Anachronicle.Contracts.WorkItems.WorkItemStatus.InProgress);

        result.Value.Todos.Select(t => t.Description).Should().ContainInOrder("First", "Second", "Third");

        result.Value.SubWorkItems.Should().HaveCount(2);
        result.Value.SubWorkItems.Select(st => st.Title).Should().ContainInOrder("Sub-task A", "Sub-task B");
        result.Value.SubWorkItems[0].Status.Should().Be(Anachronicle.Contracts.WorkItems.WorkItemStatus.Completed);
        result.Value.SubWorkItems[1].Status.Should().Be(Anachronicle.Contracts.WorkItems.WorkItemStatus.Blocked);
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsNotFoundError()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new GetWorkItemByIdQueryHandler(dbContext, NullLogger<GetWorkItemByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetWorkItemByIdQuery("WRK-999"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
        result.Error!.Code.Should().Be("WorkItem.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_WhenTaskHasNotes_ProjectsNotesCount()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var task = new WorkItem
        {
            Title = "Task with notes",
            Objective = "Verify NotesCount projection",
            Notes =
            [
                new WorkItemNote { Content = "First note", Author = "Agent" },
                new WorkItemNote { Content = "Second note", Author = "Developer" }
            ]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetWorkItemByIdQueryHandler(dbContext, NullLogger<GetWorkItemByIdQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetWorkItemByIdQuery(task.WorkItemId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.NotesCount.Should().Be(2);
    }
}
