using System.Text.Json;
using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Api.Mcp.Formatting;
using Anachronicle.Api.Mcp.Tools;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Xunit;

namespace Anachronicle.Tests.Integration.Mcp;

/// <summary>
/// Integration tests verifying the <c>task_initialize</c> MCP tool execution, tool registration, and PostgreSQL persistence.
/// </summary>
public class TaskInitializeIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskInitializeIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public TaskInitializeIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private IServiceScope CreateScope() => _factory.Services.CreateScope();

    [Fact]
    public void McpServer_ToolDiscovery_RegistersTaskInitializeTool()
    {
        // Act
        var tools = _factory.Services.GetServices<McpServerTool>().ToList();

        // Assert
        tools.Should().Contain(t => t.ProtocolTool.Name == "task_initialize");
        var taskInitTool = tools.First(t => t.ProtocolTool.Name == "task_initialize");
        taskInitTool.ProtocolTool.Description.Should().Contain("Initializes a new task");
    }

    [Fact]
    public async Task InitializeTask_WithoutTodos_PersistsTaskInPostgreSqlAndReturnsResult()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var formatter = scope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);

        var command = new TaskInitializeCommand(
            Title: "Implement task initialization",
            Objective: "Complete MCP task_initialize tool",
            Type: "Development",
            Context: "Reference US-01");

        // Act
        var result = await tools.InitializeTask(command);

        // Assert - Return payload
        result.Should().NotBeNull();
        result.StructuredContent.Should().NotBeNull();
        var payload = JsonSerializer.Deserialize<TaskInitializeResult>(result.StructuredContent!.Value.GetRawText())!;
        payload.TaskId.Should().StartWith("TSK-");
        payload.Title.Should().Be("Implement task initialization");
        payload.Type.Should().Be("Development");
        payload.Status.Should().Be("Open");
        payload.TodoCount.Should().Be(0);
        payload.CreatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(10));
        payload.Message.Should().Contain(payload.TaskId);

        // Assert - Database state in PostgreSQL
        var saved = await dbContext.Tasks
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Title == "Implement task initialization");

        saved.Should().NotBeNull();
        saved!.TaskId.Should().Be(payload.TaskId);
        saved.Objective.Should().Be("Complete MCP task_initialize tool");
        saved.ContextSummary.Should().Be("Reference US-01");
        saved.Type.Should().Be(TaskRecordType.Development);
        saved.Status.Should().Be(TaskRecordStatus.Open);
        saved.Todos.Should().BeEmpty();
    }

    [Fact]
    public async Task InitializeTask_WithTodos_PersistsTaskAndTodosWithSequentialOrder()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var formatter = scope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);

        var command = new TaskInitializeCommand(
            Title: "Task with Todos",
            Objective: "Verify todo checklist creation",
            InitialTodos: ["Setup migrations", "Implement tool", "Write tests"]);

        // Act
        var result = await tools.InitializeTask(command);

        // Assert - Return payload
        result.Should().NotBeNull();
        result.StructuredContent.Should().NotBeNull();
        var payload = JsonSerializer.Deserialize<TaskInitializeResult>(result.StructuredContent!.Value.GetRawText())!;
        payload.TodoCount.Should().Be(3);

        // Assert - Database state in PostgreSQL
        var saved = await dbContext.Tasks
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Title == "Task with Todos");

        saved.Should().NotBeNull();
        saved!.Todos.Should().HaveCount(3);
        saved.Todos.Select(t => t.Description).Should().ContainInOrder("Setup migrations", "Implement tool", "Write tests");
        saved.Todos.Select(t => t.OrderIndex).Should().ContainInOrder(0, 1, 2);
        saved.Todos.Should().OnlyContain(t => !t.IsCompleted);
    }

    [Fact]
    public async Task InitializeTask_WithParentTaskId_MaintainsHierarchy()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var formatter = scope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);

        var parentResult = await tools.InitializeTask(new TaskInitializeCommand("Parent Epic Task", "Parent DoD"));
        parentResult.StructuredContent.Should().NotBeNull();
        var parentPayload = JsonSerializer.Deserialize<TaskInitializeResult>(parentResult.StructuredContent!.Value.GetRawText())!;

        // Act
        var childResult = await tools.InitializeTask(new TaskInitializeCommand("Subtask Item", "Child DoD", ParentTaskId: parentPayload.TaskId));
        childResult.IsError.GetValueOrDefault().Should().BeFalse();

        // Assert - Database state in PostgreSQL
        var childRecord = await dbContext.Tasks
            .Include(t => t.ParentTask)
            .FirstOrDefaultAsync(t => t.Title == "Subtask Item");

        childRecord.Should().NotBeNull();
        childRecord!.ParentTaskId.Should().NotBeNull();
        childRecord.ParentTask.Should().NotBeNull();
        childRecord.ParentTask!.TaskId.Should().Be(parentPayload.TaskId);
    }

    [Fact]
    public async Task InitializeTask_WhenParentTaskIdDoesNotExist_ReturnsErrorResult()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = scope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);

        // Act
        var result = await tools.InitializeTask(new TaskInitializeCommand("Orphan Task", "DoD", ParentTaskId: "TSK-99999"));

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeTrue();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Contain("does not exist");
    }

    [Fact]
    public async Task InitializeTask_WhenValidationFails_ReturnsErrorResultWithoutThrowing()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = scope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);

        // Act
        var result = await tools.InitializeTask(new TaskInitializeCommand(Title: "", Objective: ""));

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeTrue();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Contain("Title is required");
    }
}
