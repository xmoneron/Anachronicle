using System.Net;
using System.Net.Http.Json;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Contracts.WorkItems;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using DomainTodoItem = Anachronicle.Api.Domain.Entities.TodoItem;
using DomainWorkItem = Anachronicle.Api.Domain.Entities.WorkItem;
using DomainWorkItemStatus = Anachronicle.Api.Domain.Entities.WorkItemStatus;
using DomainWorkItemType = Anachronicle.Api.Domain.Entities.WorkItemType;

namespace Anachronicle.Tests.Integration.Controllers;

/// <summary>
/// Integration tests verifying the <c>/api/work-items</c> REST endpoint against a live PostgreSQL Testcontainer.
/// </summary>
public class WorkItemsEndpointIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemsEndpointIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public WorkItemsEndpointIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private IServiceScope CreateScope() => _factory.Services.CreateScope();

    [Fact]
    public async Task GetActiveTasks_ReturnsHttp200AndValidActiveTasksList()
    {
        // Arrange
        using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var uniquePrefix = Guid.NewGuid().ToString()[..8];
        var openTask = new DomainWorkItem
        {
            Title = $"{uniquePrefix} - Open Task",
            Objective = "Verify active retrieval",
            Type = DomainWorkItemType.Development,
            Status = DomainWorkItemStatus.Open,
            CreatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-5),
            UpdatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-5)
        };

        var completedTask = new DomainWorkItem
        {
            Title = $"{uniquePrefix} - Completed Task",
            Objective = "Verify exclusion of completed tasks",
            Type = DomainWorkItemType.Analysis,
            Status = DomainWorkItemStatus.Completed,
            CreatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-10),
            UpdatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-2),
            CompletedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-2)
        };

        dbContext.WorkItems.AddRange(openTask, completedTask);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/work-items");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tasks = await response.Content.ReadFromJsonAsync<List<WorkItemDto>>();
        tasks.Should().NotBeNull();
        tasks!.Should().Contain(t => t.Title == openTask.Title);
        tasks.Should().NotContain(t => t.Title == completedTask.Title);
    }

    [Fact]
    public async Task GetActiveTasks_WithNestedTodos_ReturnsTodosInOrder()
    {
        // Arrange
        using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var uniquePrefix = Guid.NewGuid().ToString()[..8];
        var taskWithTodos = new DomainWorkItem
        {
            Title = $"{uniquePrefix} - Task with Ordered Todos",
            Objective = "Verify todos order",
            Type = DomainWorkItemType.Development,
            Status = DomainWorkItemStatus.InProgress,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };

        taskWithTodos.Todos.Add(new DomainTodoItem { Id = 90002, Description = "Step 2" });
        taskWithTodos.Todos.Add(new DomainTodoItem { Id = 90001, Description = "Step 1" });
        taskWithTodos.Todos.Add(new DomainTodoItem { Id = 90003, Description = "Step 3" });

        dbContext.WorkItems.Add(taskWithTodos);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/work-items");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tasks = await response.Content.ReadFromJsonAsync<List<WorkItemDto>>();
        tasks.Should().NotBeNull();

        var matchingTask = tasks!.FirstOrDefault(t => t.Title == taskWithTodos.Title);
        matchingTask.Should().NotBeNull();
        matchingTask!.Todos.Select(t => t.Description).Should().Equal("Step 1", "Step 2", "Step 3");
        matchingTask.Todos.Select(t => t.Id).Should().Equal(90001, 90002, 90003);
    }

    [Fact]
    public async Task GetWorkItemById_WhenTaskExists_ReturnsOkWithFullDetail()
    {
        // Arrange
        using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var task = new DomainWorkItem
        {
            Title = "REST Detail Task",
            Objective = "Expose GET /api/work-items/{taskId}",
            Type = DomainWorkItemType.Development,
            Status = DomainWorkItemStatus.InProgress,
            ContextSummary = "## Context\nDetails here.",
            Todos = [new DomainTodoItem { Description = "Verify endpoint", IsCompleted = true }]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync($"/api/work-items/{task.WorkItemId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<WorkItemDetailDto>();
        dto.Should().NotBeNull();
        dto!.WorkItemId.Should().Be(task.WorkItemId);
        dto.Title.Should().Be("REST Detail Task");
        dto.ContextSummary.Should().Be("## Context\nDetails here.");
        dto.Todos.Should().ContainSingle(t => t.Description == "Verify endpoint" && t.IsCompleted);
    }

    [Fact]
    public async Task GetWorkItemById_WhenFormatIsInvalid_ReturnsBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/work-items/INVALID-ID");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetWorkItemById_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/work-items/WRK-999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetActiveTasks_WhenIncludeCompletedIsTrue_ReturnsCompletedTasks()
    {
        // Arrange
        using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var uniquePrefix = Guid.NewGuid().ToString()[..8];
        var completedTask = new DomainWorkItem
        {
            Title = $"{uniquePrefix} - Completed Task",
            Objective = "Included when requested",
            Status = DomainWorkItemStatus.Completed,
            CompletedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.WorkItems.Add(completedTask);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/work-items?includeCompleted=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tasks = await response.Content.ReadFromJsonAsync<List<WorkItemDto>>();
        tasks.Should().NotBeNull();
        tasks!.Should().Contain(t => t.Title == completedTask.Title && t.Status == WorkItemStatus.Completed);
    }
}
