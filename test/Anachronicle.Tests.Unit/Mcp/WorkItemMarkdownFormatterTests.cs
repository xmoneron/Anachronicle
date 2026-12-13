using Anachronicle.Api.Application.WorkItems.Commands.AddTodo;
using Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;
using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;
using Anachronicle.Api.Mcp.Formatting;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying compact ISO-8601 Markdown formatting in <see cref="WorkItemMarkdownFormatter"/>.
/// </summary>
public class WorkItemMarkdownFormatterTests
{
    private readonly WorkItemMarkdownFormatter _formatter = new();

    [Fact]
    public void FormatActiveList_WhenEmpty_ReturnsEmptyStateMessage()
    {
        // Act
        var markdown = _formatter.FormatActiveList([]);

        // Assert
        markdown.Should().Be("No active work items.");
    }

    [Fact]
    public void FormatActiveList_WhenTasksExist_NormalizesOffsetsAndFormatsIso8601Dates()
    {
        // Arrange
        var updatedPlus2 = new DateTimeOffset(2026, 12, 12, 18, 0, 0, TimeSpan.FromHours(2));
        var updatedUtc = new DateTimeOffset(2026, 12, 12, 15, 0, 0, TimeSpan.Zero);
        IReadOnlyList<ActiveWorkItemSummaryDto> tasks =
        [
            new ActiveWorkItemSummaryDto("WRK-2", "Fix redirect", "Development", "InProgress", 1, 3, "WRK-1", updatedPlus2),
            new ActiveWorkItemSummaryDto("WRK-1", "Auth epic", "Analysis", "Open", 0, 2, null, updatedUtc)
        ];

        var expected = string.Join('\n',
        [
            "# Active Work Items (2)",
            "- **WRK-2** [InProgress | Development] Fix redirect (1/3 todos, parent: WRK-1, updated: 2026-12-12T16:00:00.0000000Z)",
            "- **WRK-1** [Open | Analysis] Auth epic (0/2 todos, updated: 2026-12-12T15:00:00.0000000Z)"
        ]);

        // Act
        var markdown = _formatter.FormatActiveList(tasks);

        // Assert
        markdown.Should().Be(expected);
    }

    [Fact]
    public void FormatWorkItemDetail_IncludesIso8601MetadataNotesCountTodoIdsAndLinks()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 14, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 15, 30, 0, TimeSpan.Zero);
        var completed = new DateTimeOffset(2026, 12, 12, 16, 0, 0, TimeSpan.Zero);

        var dto = new WorkItemDetailDto(
            WorkItemId: "WRK-10",
            Title: "Implement handoff",
            Objective: "Allow agents to resume tasks cleanly",
            Type: WorkItemType.Development,
            Status: WorkItemStatus.Completed,
            ContextSummary: "Found root cause in `AuthService.cs`.",
            ParentWorkItem: new WorkItemReferenceDto("WRK-1", "Epic", WorkItemStatus.InProgress),
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            CompletedAtUtc: completed,
            Todos:
            [
                new TodoItemDto(1, "Add query", true, created, updated),
                new TodoItemDto(2, "Add tests", false, created, null)
            ],
            SubWorkItems:
            [
                new WorkItemReferenceDto("WRK-11", "Sub-task A", WorkItemStatus.Open)
            ],
            NotesCount: 4);

        var expected = string.Join('\n',
        [
            "# WRK-10: Implement handoff",
            "- **Status**: Completed | **Type**: Development",
            "- **Created**: 2026-12-12T14:00:00.0000000Z | **Updated**: 2026-12-12T15:30:00.0000000Z | **Completed**: 2026-12-12T16:00:00.0000000Z",
            "- **Notes**: 4",
            "- **Parent**: WRK-1 [InProgress] Epic",
            "",
            "## Objective",
            "Allow agents to resume tasks cleanly",
            "",
            "## Context",
            "Found root cause in `AuthService.cs`.",
            "",
            "## Todos (1/2)",
            "- [x] Add query [#1]",
            "- [ ] Add tests [#2]",
            "",
            "## Sub-items (1)",
            "- **WRK-11** [Open] Sub-task A"
        ]);

        // Act
        var markdown = _formatter.FormatWorkItemDetail(dto);

        // Assert
        markdown.Should().Be(expected);
    }

    [Fact]
    public void FormatWorkItemDetail_WhenOptionalFieldsAndCollectionsAreEmpty_OmitsOptionalSections()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 14, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 15, 0, 0, TimeSpan.Zero);

        var dto = new WorkItemDetailDto(
            WorkItemId: "WRK-3",
            Title: "Minimal task",
            Objective: "Verify minimal output",
            Type: WorkItemType.General,
            Status: WorkItemStatus.Open,
            ContextSummary: null,
            ParentWorkItem: null,
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            CompletedAtUtc: null,
            Todos: [],
            SubWorkItems: [],
            NotesCount: 0);

        var expected = string.Join('\n',
        [
            "# WRK-3: Minimal task",
            "- **Status**: Open | **Type**: General",
            "- **Created**: 2026-12-12T14:00:00.0000000Z | **Updated**: 2026-12-12T15:00:00.0000000Z",
            "- **Notes**: 0",
            "",
            "## Objective",
            "Verify minimal output",
            "",
            "## Todos (0/0)",
            "_None_"
        ]);

        // Act
        var markdown = _formatter.FormatWorkItemDetail(dto);

        // Assert
        markdown.Should().Be(expected);
    }

    [Fact]
    public void FormatWorkItemNotes_WhenEmpty_ReturnsEmptyStateMessage()
    {
        // Arrange
        var dto = new WorkItemNotesDto("WRK-1", 0, false, []);

        // Act
        var markdown = _formatter.FormatWorkItemNotes(dto);

        // Assert
        markdown.Should().Be("No notes recorded for WRK-1.");
    }

    [Fact]
    public void FormatWorkItemNotes_WhenPageIsEmptyButNotesExist_ReturnsEmptyPageMessage()
    {
        // Arrange
        var dto = new WorkItemNotesDto("WRK-1", TotalCount: 5, HasMore: false, Notes: []);

        // Act
        var markdown = _formatter.FormatWorkItemNotes(dto);

        // Assert
        markdown.Should().Be("No notes in this page for WRK-1 (total: 5).");
    }

    [Fact]
    public void FormatWorkItemNotes_WhenPaginatedWithHasMore_IncludesNoteIdsAndPaginationHint()
    {
        // Arrange
        var t1 = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var t2 = new DateTimeOffset(2026, 12, 12, 11, 0, 0, TimeSpan.Zero);
        var dto = new WorkItemNotesDto(
            WorkItemId: "WRK-5",
            TotalCount: 6,
            HasMore: true,
            Notes:
            [
                new WorkItemNoteDto(11, "Checked query plan.", "Agent", t1),
                new WorkItemNoteDto(12, "Added composite index.", "Xavier", t2)
            ]);

        var expected = string.Join('\n',
        [
            "# Notes for WRK-5 (showing 2 of 6)",
            "",
            "## [#11] 2026-12-12T10:00:00.0000000Z — Agent",
            "Checked query plan.",
            "",
            "## [#12] 2026-12-12T11:00:00.0000000Z — Xavier",
            "Added composite index.",
            "",
            "_More older notes available (increase offset to paginate)._"
        ]);

        // Act
        var markdown = _formatter.FormatWorkItemNotes(dto);

        // Assert
        markdown.Should().Be(expected);
    }

    [Fact]
    public void FormatWorkItemNotes_WhenHasMoreIsFalse_OmitsPaginationHint()
    {
        // Arrange
        var t1 = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var dto = new WorkItemNotesDto(
            WorkItemId: "WRK-5",
            TotalCount: 1,
            HasMore: false,
            Notes: [new WorkItemNoteDto(11, "Only note.", "Agent", t1)]);

        var expected = string.Join('\n',
        [
            "# Notes for WRK-5 (showing 1 of 1)",
            "",
            "## [#11] 2026-12-12T10:00:00.0000000Z — Agent",
            "Only note."
        ]);

        // Act
        var markdown = _formatter.FormatWorkItemNotes(dto);

        // Assert
        markdown.Should().Be(expected);
    }

    [Theory]
    [InlineData(true, "completed")]
    [InlineData(false, "pending")]
    public void FormatTodoUpdated_FormatsExpectedCompletionState(bool isCompleted, string expectedState)
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 5, 0, TimeSpan.Zero);
        var result = new UpdateTodoResult("WRK-1", 4, "Write tests", isCompleted, isCompleted ? now : null, now);

        // Act
        var markdown = _formatter.FormatTodoUpdated(result);

        // Assert
        markdown.Should().Be($"Updated todo [#4] on **WRK-1** to **{expectedState}**: Write tests (updated: 2026-12-12T12:05:00.0000000Z).");
    }

    [Fact]
    public void FormatTodoAdded_ReturnsCompactIso8601Confirmation()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 5, 0, TimeSpan.Zero);
        var result = new AddTodoResult("WRK-1", 5, "Send summary", now);

        // Act
        var markdown = _formatter.FormatTodoAdded(result);

        // Assert
        markdown.Should().Be("Added todo [#5] to **WRK-1**: Send summary (updated: 2026-12-12T12:05:00.0000000Z).");
    }

    [Fact]
    public void FormatStatusUpdated_WhenCompleted_IncludesCompletedTimestamp()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 5, 0, TimeSpan.Zero);
        var result = new UpdateWorkItemStatusResult("WRK-1", "InProgress", "Completed", now, now);

        // Act
        var markdown = _formatter.FormatStatusUpdated(result);

        // Assert
        markdown.Should().Be("Updated **WRK-1** status: InProgress -> **Completed** (updated: 2026-12-12T12:05:00.0000000Z, completed: 2026-12-12T12:05:00.0000000Z).");
    }

    [Fact]
    public void FormatStatusUpdated_WhenNotCompleted_OmitsCompletedTimestamp()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 5, 0, TimeSpan.Zero);
        var result = new UpdateWorkItemStatusResult("WRK-1", "Completed", "InProgress", null, now);

        // Act
        var markdown = _formatter.FormatStatusUpdated(result);

        // Assert
        markdown.Should().Be("Updated **WRK-1** status: Completed -> **InProgress** (updated: 2026-12-12T12:05:00.0000000Z).");
    }

    [Fact]
    public void FormatContextUpdated_ReturnsPreviousAndNewIso8601Timestamps()
    {
        // Arrange
        var prev = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var now = new DateTimeOffset(2026, 12, 12, 12, 5, 0, TimeSpan.Zero);
        var result = new UpdateWorkItemContextResult("WRK-1", 128, prev, now);

        // Act
        var markdown = _formatter.FormatContextUpdated(result);

        // Assert
        markdown.Should().Be("Updated **WRK-1** context (128 chars; previous: 2026-12-12T12:00:00.0000000Z, updated: 2026-12-12T12:05:00.0000000Z).");
    }

    [Fact]
    public void FormatNoteAdded_ReturnsCompactIso8601Confirmation()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 5, 0, TimeSpan.Zero);
        var result = new AddWorkItemNoteResult("WRK-1", 12, "Agent", now, now);

        // Act
        var markdown = _formatter.FormatNoteAdded(result);

        // Assert
        markdown.Should().Be("Added note [#12] to **WRK-1** by Agent (created: 2026-12-12T12:05:00.0000000Z, updated: 2026-12-12T12:05:00.0000000Z).");
    }
}
