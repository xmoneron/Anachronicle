using Anachronicle.Api.Application.Tasks.Dtos;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Mcp.Formatting;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying compact Markdown formatting in <see cref="TaskMarkdownFormatter"/>.
/// </summary>
public class TaskMarkdownFormatterTests
{
    private readonly TaskMarkdownFormatter _formatter = new();

    [Fact]
    public void FormatActiveList_WhenEmpty_ReturnsEmptyStateMessage()
    {
        // Act
        var markdown = _formatter.FormatActiveList([]);

        // Assert
        markdown.Should().Be("No active tasks.");
    }

    [Fact]
    public void FormatActiveList_WhenTasksExist_FormatsCompactSummaryWithoutContext()
    {
        // Arrange
        var updated = new DateTimeOffset(2026, 12, 12, 16, 0, 0, TimeSpan.Zero);
        IReadOnlyList<ActiveTaskSummaryDto> tasks =
        [
            new ActiveTaskSummaryDto("TSK-2", "Fix redirect", "Development", "InProgress", 1, 3, "TSK-1", updated),
            new ActiveTaskSummaryDto("TSK-1", "Auth epic", "Analysis", "Open", 0, 2, null, updated.AddHours(-1))
        ];

        // Act
        var markdown = _formatter.FormatActiveList(tasks);

        // Assert
        markdown.Should().Contain("# Active Tasks (2)");
        markdown.Should().Contain("**TSK-2** [InProgress | Development] Fix redirect (1/3 todos, parent: TSK-1, updated: 2026-12-12T16:00Z)");
        markdown.Should().Contain("**TSK-1** [Open | Analysis] Auth epic (0/2 todos, updated: 2026-12-12T15:00Z)");
    }

    [Fact]
    public void FormatTaskDetail_IncludesMetadataContextTodosAndLinks()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 14, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 15, 30, 0, TimeSpan.Zero);
        var completed = new DateTimeOffset(2026, 12, 12, 16, 0, 0, TimeSpan.Zero);

        var dto = new TaskDetailDto(
            TaskId: "TSK-10",
            Title: "Implement handoff",
            Objective: "Allow agents to resume tasks cleanly",
            Type: "Development",
            Status: "Completed",
            ContextSummary: "Found root cause in `AuthService.cs`.",
            ParentTask: new TaskReferenceDto("TSK-1", "Epic", "InProgress"),
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            CompletedAtUtc: completed,
            Todos:
            [
                new TodoItemResponseDto(1, 0, "Add query", true, created, updated),
                new TodoItemResponseDto(2, 1, "Add tests", false, created, null)
            ],
            SubTasks:
            [
                new TaskReferenceDto("TSK-11", "Sub-task A", "Open")
            ],
            NotesCount: 0);

        // Act
        var markdown = _formatter.FormatTaskDetail(dto);

        // Assert
        markdown.Should().Contain("# TSK-10: Implement handoff");
        markdown.Should().Contain("**Status**: Completed | **Type**: Development");
        markdown.Should().Contain("**Created**: 2026-12-12T14:00Z | **Updated**: 2026-12-12T15:30Z | **Completed**: 2026-12-12T16:00Z");
        markdown.Should().Contain("**Parent**: TSK-1 [InProgress] Epic");
        markdown.Should().Contain("## Objective\nAllow agents to resume tasks cleanly");
        markdown.Should().Contain("## Context\nFound root cause in `AuthService.cs`.");
        markdown.Should().Contain("## Todos (1/2)\n- [x] Add query\n- [ ] Add tests");
        markdown.Should().Contain("## Sub-tasks (1)\n- **TSK-11** [Open] Sub-task A");
    }
}
