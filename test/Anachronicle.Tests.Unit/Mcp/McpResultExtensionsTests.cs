using System.Text.Json;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Mcp.Extensions;
using FluentAssertions;
using ModelContextProtocol.Protocol;
using Xunit;
using Result = Anachronicle.Api.Common.Results.Result;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying the extension methods in <see cref="McpResultExtensions"/>.
/// </summary>
public class McpResultExtensionsTests
{
    private record SamplePayload(string Data);

    [Fact]
    public void ToCallToolResult_WhenTypedResultIsFailure_ReturnsErrorCallToolResult()
    {
        // Arrange
        var error = Error.Validation("Val.Code", "Validation message");
        Result<SamplePayload> result = error;

        // Act
        var toolResult = result.ToCallToolResult(p => p.Data);

        // Assert
        toolResult.IsError.Should().BeTrue();
        toolResult.Content.Should().ContainSingle();
        toolResult.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Validation message");
    }

    [Fact]
    public void ToCallToolResult_WhenTypedResultIsSuccess_ReturnsStructuredContentAndMessage()
    {
        // Arrange
        var payload = new SamplePayload("Sample text");
        Result<SamplePayload> result = payload;

        // Act
        var toolResult = result.ToCallToolResult(p => p.Data);

        // Assert
        toolResult.IsError.Should().BeFalse();
        toolResult.StructuredContent.Should().NotBeNull();

        var deserialized = JsonSerializer.Deserialize<SamplePayload>(toolResult.StructuredContent!.Value.GetRawText());
        deserialized.Should().Be(payload);

        toolResult.Content.Should().ContainSingle();
        toolResult.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Sample text");
    }

    [Fact]
    public void ToCallToolResult_WhenUntypedResultIsFailure_ReturnsErrorCallToolResult()
    {
        // Arrange
        var error = Error.NotFound("Item.NotFound", "Item not found");
        var result = Result.Failure(error);

        // Act
        var toolResult = result.ToCallToolResult("Success!");

        // Assert
        toolResult.IsError.Should().BeTrue();
        toolResult.Content.Should().ContainSingle();
        toolResult.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Item not found");
    }

    [Fact]
    public void ToCallToolResult_WhenUntypedResultIsSuccess_ReturnsSuccessWithContent()
    {
        // Arrange
        var result = Result.Success();

        // Act
        var toolResult = result.ToCallToolResult("Operation completed");

        // Assert
        toolResult.IsError.Should().BeFalse();
        toolResult.Content.Should().ContainSingle();
        toolResult.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Operation completed");
    }

    [Fact]
    public void ToMarkdownToolResult_WhenFailure_ReturnsErrorWithoutStructuredContent()
    {
        // Arrange
        var error = Error.NotFound("WorkItem.NotFound", "Task WRK-99 not found");
        Result<SamplePayload> result = error;

        // Act
        var toolResult = result.ToMarkdownToolResult(p => p.Data);

        // Assert
        toolResult.IsError.Should().BeTrue();
        toolResult.StructuredContent.Should().BeNull();
        toolResult.Content.Should().ContainSingle();
        toolResult.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("Task WRK-99 not found");
    }

    [Fact]
    public void ToMarkdownToolResult_WhenSuccess_ReturnsMarkdownTextOnlyWithoutStructuredContent()
    {
        // Arrange
        var payload = new SamplePayload("# WRK-1");
        Result<SamplePayload> result = payload;

        // Act
        var toolResult = result.ToMarkdownToolResult(p => p.Data);

        // Assert
        toolResult.IsError.Should().BeFalse();
        toolResult.StructuredContent.Should().BeNull();
        toolResult.Content.Should().ContainSingle();
        toolResult.Content[0].Should().BeOfType<TextContentBlock>()
            .Which.Text.Should().Be("# WRK-1");
    }
}
