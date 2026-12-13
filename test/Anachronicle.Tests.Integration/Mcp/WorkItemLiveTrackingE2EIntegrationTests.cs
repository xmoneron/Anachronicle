using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Api.Mcp.Formatting;
using Anachronicle.Api.Mcp.Tools;
using Anachronicle.Contracts.WorkItems;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Xunit;

namespace Anachronicle.Tests.Integration.Mcp;

/// <summary>
/// End-to-end integration tests verifying all US-03 backend scenarios across MCP tools, PostgreSQL persistence, and REST endpoints.
/// </summary>
public partial class WorkItemLiveTrackingE2EIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemLiveTrackingE2EIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory backed by PostgreSQL Testcontainers.</param>
    public WorkItemLiveTrackingE2EIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private IServiceScope CreateScope() => _factory.Services.CreateScope();

    private static WorkItemTools CreateTools(IServiceScope scope) => new(
        scope.ServiceProvider.GetRequiredService<IMediator>(),
        scope.ServiceProvider.GetRequiredService<IWorkItemMarkdownFormatter>());

    [Fact]
    public void McpServer_RegistersAllUs03ToolsAndServerInstructions()
    {
        using var scope = CreateScope();
        var toolNames = scope.ServiceProvider
            .GetServices<McpServerTool>()
            .Select(t => t.ProtocolTool.Name)
            .ToList();

        toolNames.Should().Contain([
            "work_item_update_todo",
            "work_item_add_todo",
            "work_item_update_status",
            "work_item_update_context",
            "work_item_add_note",
            "work_item_list_notes"
        ]);

        var serverOptions = scope.ServiceProvider.GetRequiredService<IOptions<McpServerOptions>>().Value;
        serverOptions.ServerInstructions.Should().Contain("lastKnownUpdatedAtUtc").And.Contain("[note #id]");
    }

    [Fact]
    public async Task LiveMutationsAndConcurrencyGuard_PersistAcrossPostgreSql()
    {
        using var scope = CreateScope();
        var tools = CreateTools(scope);

        var initResult = await tools.InitializeWorkItem(new WorkItemInitializeCommand(
            Title: "US-03 E2E Mutations",
            Objective: "Validate status, todos, and context concurrency guard",
            InitialTodos: ["Inspect projection"]));
        var taskId = JsonSerializer.Deserialize<WorkItemInitializeResult>(initResult.StructuredContent!.Value.GetRawText())!.WorkItemId;

        var inProgressResult = await tools.UpdateWorkItemStatus(taskId, "InProgress");
        GetMarkdown(inProgressResult).Should().Contain("Open -> **InProgress**");

        var getMarkdown = GetMarkdown(await tools.GetWorkItem(taskId));
        var initialTodoId = int.Parse(TodoIdRegex().Match(getMarkdown).Groups[1].Value, CultureInfo.InvariantCulture);
        var observedUpdatedAt = DateTimeOffset.Parse(UpdatedTimestampRegex().Match(getMarkdown).Groups[1].Value, CultureInfo.InvariantCulture);

        var toggleResult = await tools.UpdateTodo(taskId, initialTodoId, true);
        GetMarkdown(toggleResult).Should().Contain($"Updated todo [#{initialTodoId}]").And.Contain("**completed**");

        var addTodoResult = await tools.AddTodo(taskId, "Send summary email to PO");
        GetMarkdown(addTodoResult).Should().Contain("Send summary email to PO");

        // Re-read after todo mutations, then update context with matching timestamp and verify stale conflict.
        var refreshedMarkdown = GetMarkdown(await tools.GetWorkItem(taskId));
        var refreshedUpdatedAt = DateTimeOffset.Parse(UpdatedTimestampRegex().Match(refreshedMarkdown).Groups[1].Value, CultureInfo.InvariantCulture);
        refreshedUpdatedAt.Should().BeAfter(observedUpdatedAt);

        const string updatedContext = "Synthesis citing [note #1]";
        var updateContextOk = await tools.UpdateWorkItemContext(taskId, updatedContext, refreshedUpdatedAt);
        updateContextOk.IsError.GetValueOrDefault().Should().BeFalse();
        GetMarkdown(updateContextOk).Should().Contain($"{updatedContext.Length} chars");

        var updateContextConflict = await tools.UpdateWorkItemContext(taskId, "Stale overwrite attempt", refreshedUpdatedAt);
        updateContextConflict.IsError.Should().BeTrue();
        GetMarkdown(updateContextConflict).Should().Contain("was modified at");

        // Completed -> Paused clears CompletedAtUtc.
        GetMarkdown(await tools.UpdateWorkItemStatus(taskId, "Completed")).Should().Contain("completed:");
        (await tools.UpdateWorkItemStatus(taskId, "Paused")).IsError.GetValueOrDefault().Should().BeFalse();

        WorkItemIdParser.TryParse(taskId, out var numericId).Should().BeTrue();
        using var verifyScope = CreateScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<AnachronicleDbContext>();
        var persisted = await db.WorkItems.AsNoTracking().SingleAsync(t => t.Id == numericId);
        persisted.CompletedAtUtc.Should().BeNull();
        persisted.ContextSummary.Should().Be(updatedContext);
    }

    [Fact]
    public async Task JournalingProgressiveDisclosureAndPagination_WorkAcrossMcpAndRest()
    {
        using var scope = CreateScope();
        var tools = CreateTools(scope);
        using var httpClient = _factory.CreateClient();

        var initResult = await tools.InitializeWorkItem(new WorkItemInitializeCommand(
            Title: "US-03 E2E Journaling",
            Objective: "Validate progressive disclosure and note pagination"));
        var taskId = JsonSerializer.Deserialize<WorkItemInitializeResult>(initResult.StructuredContent!.Value.GetRawText())!.WorkItemId;

        GetMarkdown(await tools.AddWorkItemNote(taskId, "NOTE_SECRET_1: Switched to projection")).Should().Contain("by Agent");
        GetMarkdown(await tools.AddWorkItemNote(taskId, "NOTE_SECRET_2: Reviewed index plan", "Xavier")).Should().Contain("by Xavier");
        (await tools.AddWorkItemNote(taskId, "NOTE_SECRET_3: Ready for handoff")).IsError.GetValueOrDefault().Should().BeFalse();

        // Progressive disclosure: work_item_get reports note count without note bodies.
        var detailMarkdown = GetMarkdown(await tools.GetWorkItem(taskId));
        detailMarkdown.Should().Contain("- **Notes**: 3");
        detailMarkdown.Should().NotContain("NOTE_SECRET_1").And.NotContain("NOTE_SECRET_2").And.NotContain("NOTE_SECRET_3");

        // MCP pagination (most recent first, rendered chronologically).
        var page1Md = GetMarkdown(await tools.ListWorkItemNotes(taskId, limit: 2, offset: 0));
        page1Md.Should().Contain("showing 2 of 3").And.Contain("NOTE_SECRET_2").And.Contain("NOTE_SECRET_3").And.Contain("More older notes available");
        page1Md.Should().NotContain("NOTE_SECRET_1");

        var page2Md = GetMarkdown(await tools.ListWorkItemNotes(taskId, limit: 2, offset: 2));
        page2Md.Should().Contain("showing 1 of 3").And.Contain("NOTE_SECRET_1");
        page2Md.Should().NotContain("More older notes available");

        // REST GET /api/work-items/{taskId}/notes (200, 400, 404).
        var restPage = await httpClient.GetFromJsonAsync<WorkItemNotesDto>($"/api/work-items/{taskId}/notes?limit=2&offset=0");
        restPage.Should().NotBeNull();
        restPage!.TotalCount.Should().Be(3);
        restPage.HasMore.Should().BeTrue();
        restPage.Notes.Select(n => n.Content).Should().ContainInOrder(
            "NOTE_SECRET_2: Reviewed index plan",
            "NOTE_SECRET_3: Ready for handoff");

        (await httpClient.GetAsync($"/api/work-items/{taskId}/notes?offset=5")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await httpClient.GetAsync("/api/work-items/WRK-999999/notes")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SkillEndpoint_ServesReadmeIndexAndDownloadableZipArchive()
    {
        using var httpClient = _factory.CreateClient();

        using var readmeResponse = await httpClient.GetAsync("/skills");
        readmeResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        readmeResponse.Content.Headers.ContentType?.MediaType.Should().Be("text/markdown");
        readmeResponse.Content.Headers.ContentType?.CharSet.Should().Be("utf-8");

        var readme = await readmeResponse.Content.ReadAsStringAsync();
        readme.Should().Contain("# Anachronicle Agent Skills")
            .And.Contain("/skills/anachronicle-mcp.zip");

        using var zipResponse = await httpClient.GetAsync("/skills/anachronicle-mcp.zip");
        zipResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        zipResponse.Content.Headers.ContentType?.MediaType.Should().Be("application/zip");

        await using var zipStream = await zipResponse.Content.ReadAsStreamAsync();
        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);
        var entry = archive.GetEntry("SKILL.md");
        entry.Should().NotBeNull();

        using var reader = new StreamReader(entry!.Open());
        var skillContent = await reader.ReadToEndAsync();
        skillContent.Should().Contain("name: anachronicle-mcp")
            .And.Contain("[note #id]")
            .And.Contain("lastKnownUpdatedAtUtc");

        using var missingResponse = await httpClient.GetAsync("/skills/unknown-skill.zip");
        missingResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static string GetMarkdown(CallToolResult result) =>
        result.Content[0].Should().BeOfType<TextContentBlock>().Subject.Text;

    [GeneratedRegex(@"- \[ \] Inspect projection \[#(\d+)\]")]
    private static partial Regex TodoIdRegex();

    [GeneratedRegex(@"\*\*Updated\*\*: ([^\s|]+)")]
    private static partial Regex UpdatedTimestampRegex();
}
