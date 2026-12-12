using System.Text.Json;
using Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;
using Anachronicle.Api.Application.Tasks.Commands.AddTodo;
using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Mcp.Formatting;
using Anachronicle.Api.Mcp.Tools;
using FluentAssertions;
using Mediator;
using ModelContextProtocol.Protocol;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying that <see cref="TaskTools"/> dispatches commands/queries via <see cref="IMediator"/> and formats MCP <see cref="CallToolResult"/> payloads.
/// </summary>
public class TaskToolsTests
{
    private readonly IMediator _mediator = Substitute.For<IMediator>();
    private readonly ITaskMarkdownFormatter _formatter = new TaskMarkdownFormatter();

    [Fact]
    public async Task InitializeTask_WhenMediatorSucceeds_ReturnsSuccessCallToolResult()
    {
        // Arrange
        var command = new TaskInitializeCommand(Title: "Task", Objective: "DoD");
        var expectedResult = new TaskInitializeResult(
            TaskId: "TSK-1",
            Title: "Task",
            Type: "Development",
            Status: "Open",
            TodoCount: 0,
            CreatedAtUtc: DateTimeOffset.UtcNow,
            Message: "Success");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<TaskInitializeResult>.Success(expectedResult)));

        var tools = new TaskTools(_mediator, _formatter);

        // Act
        var result = await tools.InitializeTask(command);

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeFalse();
        result.StructuredContent.Should().NotBeNull();
        var deserialized = JsonSerializer.Deserialize<TaskInitializeResult>(result.StructuredContent!.Value.GetRawText());
        deserialized.Should().Be(expectedResult);
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Success");
    }

    [Fact]
    public async Task InitializeTask_WhenMediatorFails_ReturnsErrorCallToolResult()
    {
        // Arrange
        var command = new TaskInitializeCommand(Title: "", Objective: "");
        var error = Error.Validation("Task.ValidationFailed", "Title is required");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<TaskInitializeResult>.Failure(error)));

        var tools = new TaskTools(_mediator, _formatter);

        // Act
        var result = await tools.InitializeTask(command);

        // Assert
        result.Should().NotBeNull();
        result.IsError.Should().BeTrue();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Title is required");
    }

    [Fact]
    public async Task ListActiveTasks_WhenMediatorSucceeds_ReturnsMarkdownTextOnly()
    {
        // Arrange
        IReadOnlyList<ActiveTaskSummaryDto> summaries =
        [
            new ActiveTaskSummaryDto("TSK-1", "Active task", "Development", "Open", 0, 1, null, DateTimeOffset.UtcNow)
        ];

        _mediator.Send(Arg.Any<GetActiveTasksSummaryQuery>(), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<IReadOnlyList<ActiveTaskSummaryDto>>.Success(summaries)));

        var tools = new TaskTools(_mediator, _formatter);

        // Act
        var result = await tools.ListActiveTasks();

        // Assert
        result.IsError.Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Contain("TSK-1");
    }

    [Fact]
    public async Task GetTask_WhenMediatorFails_ReturnsErrorCallToolResult()
    {
        // Arrange
        var error = Error.NotFound("Task.NotFound", "Task 'TSK-99' was not found.");

        _mediator.Send(Arg.Is<GetTaskByIdQuery>(q => q.TaskId == "TSK-99"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<TaskDetailDto>.Failure(error)));

        var tools = new TaskTools(_mediator, _formatter);

        // Act
        var result = await tools.GetTask("TSK-99");

        // Assert
        result.IsError.Should().BeTrue();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Task 'TSK-99' was not found.");
    }

    [Fact]
    public async Task ListTaskNotes_WhenLimitOmitted_DefaultsTo20AndReturnsMarkdownOnly()
    {
        // Arrange
        var dto = new TaskNotesDto("TSK-1", 1, false, [new TaskNoteDto(7, "Decision note", "Agent", new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero))]);
        _mediator.Send(Arg.Is<GetTaskNotesQuery>(q => q.TaskId == "TSK-1" && q.Limit == 20 && q.Offset == null), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<TaskNotesDto>.Success(dto)));

        var tools = new TaskTools(_mediator, _formatter);

        // Act
        var result = await tools.ListTaskNotes("TSK-1");

        // Assert
        AssertCompactMarkdownSuccess(result, "[#7]");
        result.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain("Decision note");
    }

    [Fact]
    public async Task ListTaskNotes_WhenLimitAndOffsetProvided_ForwardsPaginationParameters()
    {
        // Arrange
        var dto = new TaskNotesDto("TSK-1", 10, true, []);
        _mediator.Send(Arg.Is<GetTaskNotesQuery>(q => q.TaskId == "TSK-1" && q.Limit == 5 && q.Offset == 10), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<TaskNotesDto>.Success(dto)));

        var tools = new TaskTools(_mediator, _formatter);

        // Act
        var result = await tools.ListTaskNotes("TSK-1", limit: 5, offset: 10);

        // Assert
        AssertCompactMarkdownSuccess(result, "total: 10");
    }

    [Fact]
    public async Task MutationTools_WhenMediatorSucceeds_ForwardArgumentsAndReturnCompactMarkdown()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);
        var lastKnown = now.AddMinutes(-1);

        _mediator.Send(Arg.Is<UpdateTodoCommand>(c => c.TaskId == "TSK-1" && c.TodoId == 4 && c.IsCompleted), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<UpdateTodoResult>.Success(new UpdateTodoResult("TSK-1", 4, "Step", true, now, now))));
        _mediator.Send(Arg.Is<AddTodoCommand>(c => c.TaskId == "TSK-1" && c.Description == "Next"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<AddTodoResult>.Success(new AddTodoResult("TSK-1", 5, 1, "Next", now))));
        _mediator.Send(Arg.Is<UpdateTaskStatusCommand>(c => c.TaskId == "TSK-1" && c.Status == "InProgress"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<UpdateTaskStatusResult>.Success(new UpdateTaskStatusResult("TSK-1", "Open", "InProgress", null, now))));
        _mediator.Send(Arg.Is<UpdateTaskContextCommand>(c => c.TaskId == "TSK-1" && c.ContextSummary == "Summary" && c.LastKnownUpdatedAtUtc == lastKnown), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<UpdateTaskContextResult>.Success(new UpdateTaskContextResult("TSK-1", 42, lastKnown, now))));
        _mediator.Send(Arg.Is<AddTaskNoteCommand>(c => c.TaskId == "TSK-1" && c.Content == "Logged decision" && c.Author == "Xavier"), Arg.Any<CancellationToken>())
            .Returns(ValueTask.FromResult(Result<AddTaskNoteResult>.Success(new AddTaskNoteResult("TSK-1", 9, "Xavier", now, now))));

        var tools = new TaskTools(_mediator, _formatter);

        // Act & Assert
        AssertCompactMarkdownSuccess(await tools.UpdateTodo("TSK-1", 4, true), "[#4]");
        AssertCompactMarkdownSuccess(await tools.AddTodo("TSK-1", "Next"), "[#5]");
        AssertCompactMarkdownSuccess(await tools.UpdateTaskStatus("TSK-1", "InProgress"), "**InProgress**");
        AssertCompactMarkdownSuccess(await tools.UpdateTaskContext("TSK-1", "Summary", lastKnown), "42 chars");
        AssertCompactMarkdownSuccess(await tools.AddTaskNote("TSK-1", "Logged decision", "Xavier"), "[#9]");
    }

    private static void AssertCompactMarkdownSuccess(CallToolResult result, string expectedSnippet)
    {
        result.IsError.Should().BeFalse();
        result.StructuredContent.Should().BeNull();
        result.Content.Should().ContainSingle();
        result.Content[0].Should().BeOfType<TextContentBlock>().Which.Text.Should().Contain(expectedSnippet);
    }
}
