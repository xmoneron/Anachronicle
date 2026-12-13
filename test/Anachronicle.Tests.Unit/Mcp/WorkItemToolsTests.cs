using System.Text.Json;
using Anachronicle.Api.Application.WorkItems.Commands.AddTodo;
using Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;
using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
using Anachronicle.Api.Application.WorkItems.Queries.GetActiveWorkItemsSummary;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Mcp.Formatting;
using Anachronicle.Api.Mcp.Tools;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Mediator;
using ModelContextProtocol.Protocol;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying that <see cref="WorkItemTools"/> dispatches commands/queries via <see cref="IMediator"/> and formats MCP <see cref="CallToolResult"/> payloads.
/// </summary>
public class WorkItemToolsTests
{
    private readonly IMediator _mediator = Substitute.For<IMediator>();
    private readonly IWorkItemMarkdownFormatter _formatter = new WorkItemMarkdownFormatter();

    [Fact]
    public async Task InitializeWorkItem_WhenMediatorSucceeds_ReturnsSuccessCallToolResult()
    {
        // Arrange
        var command = new WorkItemInitializeCommand(Title: "Task", Objective: "DoD");
        var expectedResult = new WorkItemInitializeResult(
            WorkItemId: "WRK-1",
            Title: "Task",
            Type: "Development",
            Status: "Open",
            TodoCount: 0,
            CreatedAtUtc: DateTimeOffset.UtcNow,
            Message: "Success");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<WorkItemInitializeResult>.Success(expectedResult)));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act
        var result = await tools.InitializeWorkItem(command);

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeFalse();
        result.StructuredContent.Should().NotBeNull();
        var deserialized = JsonSerializer.Deserialize<WorkItemInitializeResult>(result.StructuredContent!.Value.GetRawText());
        deserialized.Should().Be(expectedResult);
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Success");
    }

    [Fact]
    public async Task InitializeWorkItem_WhenMediatorFails_ReturnsErrorCallToolResult()
    {
        // Arrange
        var command = new WorkItemInitializeCommand(Title: "", Objective: "");
        var error = Error.Validation("Task.ValidationFailed", "Title is required");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<WorkItemInitializeResult>.Failure(error)));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act
        var result = await tools.InitializeWorkItem(command);

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeTrue();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Title is required");
    }

    [Fact]
    public async Task ListActiveWorkItems_WhenMediatorSucceeds_ReturnsMarkdownTextOnly()
    {
        // Arrange
        IReadOnlyList<ActiveWorkItemSummaryDto> summaries =
        [
            new ActiveWorkItemSummaryDto("WRK-1", "Active task", "Development", "Open", 0, 1, null, DateTimeOffset.UtcNow)
        ];

        _mediator.Send(Arg.Any<GetActiveWorkItemsSummaryQuery>(), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<IReadOnlyList<ActiveWorkItemSummaryDto>>.Success(summaries)));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act
        var result = await tools.ListActiveWorkItems();

        // Assert
        result.IsError.Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Contain("WRK-1");
    }

    [Fact]
    public async Task GetWorkItem_WhenMediatorFails_ReturnsErrorCallToolResult()
    {
        // Arrange
        var error = Error.NotFound("WorkItem.NotFound", "Task 'WRK-99' was not found.");

        _mediator.Send(Arg.Is<GetWorkItemByIdQuery>(q => q.WorkItemId == "WRK-99"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<WorkItemDetailDto>.Failure(error)));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act
        var result = await tools.GetWorkItem("WRK-99");

        // Assert
        result.IsError.Should().BeTrue();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Task 'WRK-99' was not found.");
    }

    [Fact]
    public async Task ListWorkItemNotes_WhenLimitOmitted_DefaultsTo20AndReturnsMarkdownOnly()
    {
        // Arrange
        var dto = new WorkItemNotesDto("WRK-1", 1, false, [new WorkItemNoteDto(7, "Decision note", "Agent", new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero))]);
        _mediator.Send(Arg.Is<GetWorkItemNotesQuery>(q => q.WorkItemId == "WRK-1" && q.Limit == 20 && q.Offset == null), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<WorkItemNotesDto>.Success(dto)));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act
        var result = await tools.ListWorkItemNotes("WRK-1");

        // Assert
        AssertCompactMarkdownSuccess(result, "[#7]");
        result.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain("Decision note");
    }

    [Fact]
    public async Task ListWorkItemNotes_WhenLimitAndOffsetProvided_ForwardsPaginationParameters()
    {
        // Arrange
        var dto = new WorkItemNotesDto("WRK-1", 10, true, []);
        _mediator.Send(Arg.Is<GetWorkItemNotesQuery>(q => q.WorkItemId == "WRK-1" && q.Limit == 5 && q.Offset == 10), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<WorkItemNotesDto>.Success(dto)));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act
        var result = await tools.ListWorkItemNotes("WRK-1", limit: 5, offset: 10);

        // Assert
        AssertCompactMarkdownSuccess(result, "total: 10");
    }

    [Fact]
    public async Task MutationTools_WhenMediatorSucceeds_ForwardArgumentsAndReturnCompactMarkdown()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var lastKnown = now.AddMinutes(-1);

        _mediator.Send(Arg.Is<UpdateTodoCommand>(c => c.WorkItemId == "WRK-1" && c.TodoId == 4 && c.IsCompleted), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<UpdateTodoResult>.Success(new UpdateTodoResult("WRK-1", 4, "Step", true, now, now))));
        _mediator.Send(Arg.Is<AddTodoCommand>(c => c.WorkItemId == "WRK-1" && c.Description == "Next"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<AddTodoResult>.Success(new AddTodoResult("WRK-1", 5, "Next", now))));
        _mediator.Send(Arg.Is<UpdateWorkItemStatusCommand>(c => c.WorkItemId == "WRK-1" && c.Status == "InProgress"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<UpdateWorkItemStatusResult>.Success(new UpdateWorkItemStatusResult("WRK-1", "Open", "InProgress", null, now))));
        _mediator.Send(Arg.Is<UpdateWorkItemContextCommand>(c => c.WorkItemId == "WRK-1" && c.ContextSummary == "Summary" && c.LastKnownUpdatedAtUtc == lastKnown), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<UpdateWorkItemContextResult>.Success(new UpdateWorkItemContextResult("WRK-1", 42, lastKnown, now))));
        _mediator.Send(Arg.Is<AddWorkItemNoteCommand>(c => c.WorkItemId == "WRK-1" && c.Content == "Logged decision" && c.Author == "Xavier"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<AddWorkItemNoteResult>.Success(new AddWorkItemNoteResult("WRK-1", 9, "Xavier", now, now))));

        var tools = new WorkItemTools(_mediator, _formatter);

        // Act & Assert
        AssertCompactMarkdownSuccess(await tools.UpdateTodo("WRK-1", 4, true), "[#4]");
        AssertCompactMarkdownSuccess(await tools.AddTodo("WRK-1", "Next"), "[#5]");
        AssertCompactMarkdownSuccess(await tools.UpdateWorkItemStatus("WRK-1", "InProgress"), "**InProgress**");
        AssertCompactMarkdownSuccess(await tools.UpdateWorkItemContext("WRK-1", "Summary", lastKnown), "42 chars");
        AssertCompactMarkdownSuccess(await tools.AddWorkItemNote("WRK-1", "Logged decision", "Xavier"), "[#9]");
    }

    private static void AssertCompactMarkdownSuccess(CallToolResult result, string expectedSnippet)
    {
        result.IsError.Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain(expectedSnippet);
    }
}
