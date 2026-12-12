using System.Text.Json;
using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasksSummary;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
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
/// Unit tests verifying that <see cref="TaskTools"/> delegates to <see cref="IMediator"/> and adapts <see cref="Result{TaskInitializeResult}"/> into <see cref="CallToolResult"/>.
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
}
