using System.Net;
using System.Net.Http.Json;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Anachronicle.Tests.Integration.Controllers;

/// <summary>
/// Integration tests verifying the <c>/api/tasks</c> REST endpoint against a live PostgreSQL Testcontainer.
/// </summary>
public class TasksEndpointIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TasksEndpointIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public TasksEndpointIntegrationTests(CustomWebApplicationFactory factory)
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
        var openTask = new TaskRecord
        {
            Title = $"{uniquePrefix} - Open Task",
            Objective = "Verify active retrieval",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.Open,
            CreatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-5),
            UpdatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-5)
        };

        var completedTask = new TaskRecord
        {
            Title = $"{uniquePrefix} - Completed Task",
            Objective = "Verify exclusion of completed tasks",
            Type = TaskRecordType.Analysis,
            Status = TaskRecordStatus.Completed,
            CreatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-10),
            UpdatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-2),
            CompletedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-2)
        };

        dbContext.Tasks.AddRange(openTask, completedTask);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tasks = await response.Content.ReadFromJsonAsync<List<TaskResponseDto>>();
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
        var taskWithTodos = new TaskRecord
        {
            Title = $"{uniquePrefix} - Task with Ordered Todos",
            Objective = "Verify todos order",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.InProgress,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };

        taskWithTodos.Todos.Add(new TodoItem { Description = "Step 2", OrderIndex = 1 });
        taskWithTodos.Todos.Add(new TodoItem { Description = "Step 1", OrderIndex = 0 });
        taskWithTodos.Todos.Add(new TodoItem { Description = "Step 3", OrderIndex = 2 });

        dbContext.Tasks.Add(taskWithTodos);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tasks = await response.Content.ReadFromJsonAsync<List<TaskResponseDto>>();
        tasks.Should().NotBeNull();

        var matchingTask = tasks!.FirstOrDefault(t => t.Title == taskWithTodos.Title);
        matchingTask.Should().NotBeNull();
        matchingTask!.Todos.Should().HaveCount(3);
        matchingTask.Todos.Select(t => t.Description).Should().ContainInOrder("Step 1", "Step 2", "Step 3");
    }

    [Fact]
    public async Task GetTaskById_WhenTaskExists_ReturnsOkWithFullDetail()
    {
        // Arrange
        using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var task = new TaskRecord
        {
            Title = "REST Detail Task",
            Objective = "Expose GET /api/tasks/{taskId}",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.InProgress,
            ContextSummary = "## Context\nDetails here.",
            Todos = [new TodoItem { Description = "Verify endpoint", OrderIndex = 0, IsCompleted = true }]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync($"/api/tasks/{task.TaskId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<TaskDetailDto>();
        dto.Should().NotBeNull();
        dto!.TaskId.Should().Be(task.TaskId);
        dto.Title.Should().Be("REST Detail Task");
        dto.ContextSummary.Should().Be("## Context\nDetails here.");
        dto.Todos.Should().ContainSingle(t => t.Description == "Verify endpoint" && t.IsCompleted);
    }

    [Fact]
    public async Task GetTaskById_WhenFormatIsInvalid_ReturnsBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/INVALID-ID");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTaskById_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/TSK-999999");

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
        var completedTask = new TaskRecord
        {
            Title = $"{uniquePrefix} - Completed Task",
            Objective = "Included when requested",
            Status = TaskRecordStatus.Completed,
            CompletedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.Tasks.Add(completedTask);
        await dbContext.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/tasks?includeCompleted=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskResponseDto>>();
        tasks.Should().NotBeNull();
        tasks!.Should().Contain(t => t.Title == completedTask.Title && t.Status == "Completed");
    }
}
