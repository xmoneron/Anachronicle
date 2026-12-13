using System.Text.Json;
using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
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
/// Integration tests verifying the <c>work_item_initialize</c> MCP tool execution, tool registration, and PostgreSQL persistence.
/// </summary>
public class WorkItemInitializeIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemInitializeIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public WorkItemInitializeIntegrationTests(CustomWebApplicationFactory factory)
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
        tools.Should().Contain(t => t.ProtocolTool.Name == "work_item_initialize");
        var taskInitTool = tools.First(t => t.ProtocolTool.Name == "work_item_initialize");
        taskInitTool.ProtocolTool.Description.Should().Contain("Initializes a new work item");
    }

    [Fact]
    public async Task InitializeWorkItem_WithoutTodos_PersistsTaskInPostgreSqlAndReturnsResult()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var formatter = scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);

        var command = new WorkItemInitializeCommand(
            Title: "Implement task initialization",
            Objective: "Complete MCP work_item_initialize tool",
            Type: "Development",
            Context: "Reference US-01");

        // Act
        var result = await tools.InitializeWorkItem(command);

        // Assert - Return payload
        result.Should().NotBeNull();
        result.StructuredContent.Should().NotBeNull();
        var payload = JsonSerializer.Deserialize<WorkItemInitializeResult>(result.StructuredContent!.Value.GetRawText())!;
        payload.WorkItemId.Should().StartWith("WRK-");
        payload.Title.Should().Be("Implement task initialization");
        payload.Type.Should().Be("Development");
        payload.Status.Should().Be("Open");
        payload.TodoCount.Should().Be(0);
        payload.CreatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(10));
        payload.Message.Should().Contain(payload.WorkItemId);

        // Assert - Database state in PostgreSQL
        var saved = await dbContext.WorkItems
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Title == "Implement task initialization");

        saved.Should().NotBeNull();
        saved!.WorkItemId.Should().Be(payload.WorkItemId);
        saved.Objective.Should().Be("Complete MCP work_item_initialize tool");
        saved.ContextSummary.Should().Be("Reference US-01");
        saved.Type.Should().Be(WorkItemType.Development);
        saved.Status.Should().Be(WorkItemStatus.Open);
        saved.Todos.Should().BeEmpty();
    }

    [Fact]
    public async Task InitializeWorkItem_WithTodos_PersistsTaskAndTodosWithSequentialOrder()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var formatter = scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);

        var command = new WorkItemInitializeCommand(
            Title: "Task with Todos",
            Objective: "Verify todo checklist creation",
            InitialTodos: ["Setup migrations", "Implement tool", "Write tests"]);

        // Act
        var result = await tools.InitializeWorkItem(command);

        // Assert - Return payload
        result.Should().NotBeNull();
        result.StructuredContent.Should().NotBeNull();
        var payload = JsonSerializer.Deserialize<WorkItemInitializeResult>(result.StructuredContent!.Value.GetRawText())!;
        payload.TodoCount.Should().Be(3);

        // Assert - Database state in PostgreSQL
        var saved = await dbContext.WorkItems
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Title == "Task with Todos");

        saved.Should().NotBeNull();
        saved!.Todos.OrderBy(t => t.Id).Select(t => t.Description).Should().Equal("Setup migrations", "Implement tool", "Write tests");
        saved.Todos.Should().OnlyContain(t => !t.IsCompleted);
    }

    [Fact]
    public async Task InitializeWorkItem_WithParentWorkItemId_MaintainsHierarchy()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var formatter = scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);

        var parentResult = await tools.InitializeWorkItem(new WorkItemInitializeCommand("Parent Epic Task", "Parent DoD"));
        parentResult.StructuredContent.Should().NotBeNull();
        var parentPayload = JsonSerializer.Deserialize<WorkItemInitializeResult>(parentResult.StructuredContent!.Value.GetRawText())!;

        // Act
        var childResult = await tools.InitializeWorkItem(new WorkItemInitializeCommand("Subtask Item", "Child DoD", ParentWorkItemId: parentPayload.WorkItemId));
        childResult.IsError.GetValueOrDefault().Should().BeFalse();

        // Assert - Database state in PostgreSQL
        var childRecord = await dbContext.WorkItems
            .Include(t => t.ParentWorkItem)
            .FirstOrDefaultAsync(t => t.Title == "Subtask Item");

        childRecord.Should().NotBeNull();
        childRecord!.ParentWorkItemId.Should().NotBeNull();
        childRecord.ParentWorkItem.Should().NotBeNull();
        childRecord.ParentWorkItem!.WorkItemId.Should().Be(parentPayload.WorkItemId);
    }

    [Fact]
    public async Task InitializeWorkItem_WhenParentWorkItemIdDoesNotExist_ReturnsErrorResult()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);

        // Act
        var result = await tools.InitializeWorkItem(new WorkItemInitializeCommand("Orphan Task", "DoD", ParentWorkItemId: "WRK-99999"));

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeTrue();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Contain("does not exist");
    }

    [Fact]
    public async Task InitializeWorkItem_WhenValidationFails_ReturnsErrorResultWithoutThrowing()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);

        // Act
        var result = await tools.InitializeWorkItem(new WorkItemInitializeCommand(Title: "", Objective: ""));

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeTrue();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Contain("Title is required");
    }
}
