using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Api.Mcp.Formatting;
using Anachronicle.Api.Mcp.Tools;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Xunit;

namespace Anachronicle.Tests.Integration.Mcp;

/// <summary>
/// Integration tests verifying the <c>work_item_list_active</c> MCP tool execution and PostgreSQL querying.
/// </summary>
public class WorkItemListActiveIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemListActiveIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public WorkItemListActiveIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private IServiceScope CreateScope() => _factory.Services.CreateScope();

    [Fact]
    public void Server_RegistersTaskListActiveMcpTool()
    {
        using var scope = CreateScope();
        var tools = scope.ServiceProvider.GetServices<McpServerTool>().ToList();

        tools.Should().Contain(t => t.ProtocolTool.Name == "work_item_list_active");
    }

    [Fact]
    public async Task ListActiveWorkItems_ExcludesCompletedTasksAndOmitsFullContext()
    {
        // Arrange
        var uniquePrefix = Guid.NewGuid().ToString()[..8];
        var secretContext = $"SECRET_CONTEXT_{uniquePrefix}";

        using var seedScope = CreateScope();
        var dbContext = seedScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var activeTask = new WorkItem
        {
            Title = $"{uniquePrefix} Active Task",
            Objective = "Resume work",
            Status = WorkItemStatus.Paused,
            Type = WorkItemType.Development,
            ContextSummary = secretContext,
            Todos = [new TodoItem { Description = "Step 1", IsCompleted = true }]
        };
        var completedTask = new WorkItem
        {
            Title = $"{uniquePrefix} Completed Task",
            Objective = "Finished",
            Status = WorkItemStatus.Completed,
            CompletedAtUtc = DateTimeOffset.UtcNow
        };

        dbContext.WorkItems.AddRange(activeTask, completedTask);
        await dbContext.SaveChangesAsync();

        // Act
        using var execScope = CreateScope();
        var mediator = execScope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = execScope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);
        var result = await tools.ListActiveWorkItems();

        // Assert
        result.IsError.GetValueOrDefault().Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();

        var markdown = result.Content[0].Should().BeOfType<TextContentBlock>().Subject.Text;
        markdown.Should().Contain(activeTask.WorkItemId);
        markdown.Should().Contain($"{uniquePrefix} Active Task");
        markdown.Should().Contain("(1/1 todos");
        markdown.Should().NotContain($"{uniquePrefix} Completed Task");
        markdown.Should().NotContain(secretContext);
    }
}
