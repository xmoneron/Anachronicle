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
/// Integration tests verifying the <c>work_item_get</c> MCP tool execution, read-only semantics, and PostgreSQL querying.
/// </summary>
public class WorkItemGetIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemGetIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public WorkItemGetIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private IServiceScope CreateScope() => _factory.Services.CreateScope();

    [Fact]
    public void Server_RegistersTaskGetMcpTool()
    {
        using var scope = CreateScope();
        var tools = scope.ServiceProvider.GetServices<McpServerTool>().ToList();

        tools.Should().Contain(t => t.ProtocolTool.Name == "work_item_get");
    }

    [Fact]
    public async Task GetWorkItem_WithValidId_ReturnsMarkdownWithoutMutatingStatus()
    {
        // Arrange
        using var seedScope = CreateScope();
        var dbContext = seedScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var parent = new WorkItem { Title = "Parent Epic", Objective = "Epic DoD", Status = WorkItemStatus.InProgress };
        dbContext.WorkItems.Add(parent);
        await dbContext.SaveChangesAsync();

        var task = new WorkItem
        {
            Title = "Investigate Npgsql projection",
            Objective = "Verify single-query projection",
            Type = WorkItemType.Analysis,
            Status = WorkItemStatus.Paused,
            ContextSummary = "## Notes\nAll queries use `AsNoTracking()`.",
            ParentWorkItemId = parent.Id,
            Todos =
            [
                new TodoItem { Description = "Check SQL", IsCompleted = true },
                new TodoItem { Description = "Run TI", IsCompleted = false }
            ]
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var subTask = new WorkItem
        {
            Title = "Follow-up cleanup",
            Objective = "Cleanup",
            Status = WorkItemStatus.Open,
            ParentWorkItemId = task.Id
        };
        dbContext.WorkItems.Add(subTask);
        dbContext.WorkItemNotes.Add(new WorkItemNote
        {
            WorkItemId = task.Id,
            Content = "Migration verification note",
            Author = "Agent"
        });
        await dbContext.SaveChangesAsync();

        // Act
        using var execScope = CreateScope();
        var mediator = execScope.ServiceProvider.GetRequiredService<IMediator>();
        var detailResult = await mediator.Send(new Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById.GetWorkItemByIdQuery(task.WorkItemId));
        detailResult.IsSuccess.Should().BeTrue();
        detailResult.Value.NotesCount.Should().Be(1);
        var formatter = execScope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);
        var result = await tools.GetWorkItem(task.WorkItemId);

        // Assert
        result.IsError.GetValueOrDefault().Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        var markdown = result.Content[0].Should().BeOfType<TextContentBlock>().Subject.Text;

        markdown.Should().Contain($"# {task.WorkItemId}: Investigate Npgsql projection");
        markdown.Should().Contain("**Status**: Paused | **Type**: Analysis");
        markdown.Should().Contain($"**Parent**: {parent.WorkItemId} [InProgress] Parent Epic");
        markdown.Should().Contain("All queries use `AsNoTracking()`.");
        markdown.Should().Contain("- [x] Check SQL");
        markdown.Should().Contain("- [ ] Run TI");
        markdown.Should().Contain($"**{subTask.WorkItemId}** [Open] Follow-up cleanup");

        // Verify strictly read-only
        using var verifyScope = CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var persisted = await verifyDb.WorkItems.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        persisted.Status.Should().Be(WorkItemStatus.Paused);
    }

    [Fact]
    public async Task GetWorkItem_WhenTaskIsCompleted_ReturnsFullContext()
    {
        // Arrange
        using var seedScope = CreateScope();
        var dbContext = seedScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var task = new WorkItem
        {
            Title = "Completed Task",
            Objective = "Done",
            Status = WorkItemStatus.Completed,
            ContextSummary = "PR summary notes.",
            CompletedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        // Act
        using var execScope = CreateScope();
        var mediator = execScope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = execScope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);
        var result = await tools.GetWorkItem(task.Id.ToString());

        // Assert
        result.IsError.GetValueOrDefault().Should().BeFalse();
        var markdown = result.Content[0].Should().BeOfType<TextContentBlock>().Subject.Text;
        markdown.Should().Contain("**Status**: Completed");
        markdown.Should().Contain("**Completed**:");
        markdown.Should().Contain("PR summary notes.");
    }

    [Fact]
    public async Task GetWorkItem_WhenInvalidOrNotFound_ReturnsErrorResult()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>();
        var tools = new WorkItemTools(mediator, formatter);

        // Act
        var invalidResult = await tools.GetWorkItem("INVALID-ID");
        var notFoundResult = await tools.GetWorkItem("WRK-999999");

        // Assert
        invalidResult.IsError.Should().BeTrue();
        invalidResult.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain("Invalid work item identifier format");

        notFoundResult.IsError.Should().BeTrue();
        notFoundResult.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain("WRK-999999");
    }
}
