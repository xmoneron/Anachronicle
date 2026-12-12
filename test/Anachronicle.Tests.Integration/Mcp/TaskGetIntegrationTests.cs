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
/// Integration tests verifying the <c>task_get</c> MCP tool execution, read-only semantics, and PostgreSQL querying.
/// </summary>
public class TaskGetIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskGetIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public TaskGetIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private IServiceScope CreateScope() => _factory.Services.CreateScope();

    [Fact]
    public void Server_RegistersTaskGetMcpTool()
    {
        using var scope = CreateScope();
        var tools = scope.ServiceProvider.GetServices<McpServerTool>().ToList();

        tools.Should().Contain(t => t.ProtocolTool.Name == "task_get");
    }

    [Fact]
    public async Task GetTask_WithValidId_ReturnsMarkdownWithoutMutatingStatus()
    {
        // Arrange
        using var seedScope = CreateScope();
        var dbContext = seedScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var parent = new TaskRecord { Title = "Parent Epic", Objective = "Epic DoD", Status = TaskRecordStatus.InProgress };
        dbContext.Tasks.Add(parent);
        await dbContext.SaveChangesAsync();

        var task = new TaskRecord
        {
            Title = "Investigate Npgsql projection",
            Objective = "Verify single-query projection",
            Type = TaskRecordType.Analysis,
            Status = TaskRecordStatus.Paused,
            ContextSummary = "## Notes\nAll queries use `AsNoTracking()`.",
            ParentTaskId = parent.Id,
            Todos =
            [
                new TodoItem { Description = "Check SQL", OrderIndex = 0, IsCompleted = true },
                new TodoItem { Description = "Run TI", OrderIndex = 1, IsCompleted = false }
            ]
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var subTask = new TaskRecord
        {
            Title = "Follow-up cleanup",
            Objective = "Cleanup",
            Status = TaskRecordStatus.Open,
            ParentTaskId = task.Id
        };
        dbContext.Tasks.Add(subTask);
        dbContext.TaskNotes.Add(new TaskNote
        {
            TaskRecordId = task.Id,
            Content = "Migration verification note",
            Author = "Agent"
        });
        await dbContext.SaveChangesAsync();

        // Act
        using var execScope = CreateScope();
        var mediator = execScope.ServiceProvider.GetRequiredService<IMediator>();
        var detailResult = await mediator.Send(new Anachronicle.Api.Application.Tasks.Queries.GetTaskById.GetTaskByIdQuery(task.TaskId));
        detailResult.IsSuccess.Should().BeTrue();
        detailResult.Value.NotesCount.Should().Be(1);
        var formatter = execScope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);
        var result = await tools.GetTask(task.TaskId);

        // Assert
        result.IsError.GetValueOrDefault().Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        var markdown = result.Content[0].Should().BeOfType<TextContentBlock>().Subject.Text;

        markdown.Should().Contain($"# {task.TaskId}: Investigate Npgsql projection");
        markdown.Should().Contain("**Status**: Paused | **Type**: Analysis");
        markdown.Should().Contain($"**Parent**: {parent.TaskId} [InProgress] Parent Epic");
        markdown.Should().Contain("All queries use `AsNoTracking()`.");
        markdown.Should().Contain("- [x] Check SQL");
        markdown.Should().Contain("- [ ] Run TI");
        markdown.Should().Contain($"**{subTask.TaskId}** [Open] Follow-up cleanup");

        // Verify strictly read-only
        using var verifyScope = CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var persisted = await verifyDb.Tasks.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        persisted.Status.Should().Be(TaskRecordStatus.Paused);
    }

    [Fact]
    public async Task GetTask_WhenTaskIsCompleted_ReturnsFullContext()
    {
        // Arrange
        using var seedScope = CreateScope();
        var dbContext = seedScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();

        var task = new TaskRecord
        {
            Title = "Completed Task",
            Objective = "Done",
            Status = TaskRecordStatus.Completed,
            ContextSummary = "PR summary notes.",
            CompletedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        // Act
        using var execScope = CreateScope();
        var mediator = execScope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = execScope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);
        var result = await tools.GetTask(task.Id.ToString());

        // Assert
        result.IsError.GetValueOrDefault().Should().BeFalse();
        var markdown = result.Content[0].Should().BeOfType<TextContentBlock>().Subject.Text;
        markdown.Should().Contain("**Status**: Completed");
        markdown.Should().Contain("**Completed**:");
        markdown.Should().Contain("PR summary notes.");
    }

    [Fact]
    public async Task GetTask_WhenInvalidOrNotFound_ReturnsErrorResult()
    {
        // Arrange
        using var scope = CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var formatter = scope.ServiceProvider.GetRequiredService<ITaskMarkdownFormatter>();
        var tools = new TaskTools(mediator, formatter);

        // Act
        var invalidResult = await tools.GetTask("INVALID-ID");
        var notFoundResult = await tools.GetTask("TSK-999999");

        // Assert
        invalidResult.IsError.Should().BeTrue();
        invalidResult.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain("Invalid task identifier format");

        notFoundResult.IsError.Should().BeTrue();
        notFoundResult.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain("TSK-999999");
    }
}
