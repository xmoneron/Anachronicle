using System.Text.Json;
using Anachronicle.Api.Common.Results;
using ModelContextProtocol.Protocol;
using Result = Anachronicle.Api.Common.Results.Result;

namespace Anachronicle.Api.Mcp.Extensions;

/// <summary>
/// Provides extension methods for converting operation results into Model Context Protocol (MCP) tool response objects.
/// </summary>
public static class McpResultExtensions
{
    /// <summary>
    /// Converts a typed <see cref="Result{TValue}"/> into an MCP <see cref="CallToolResult"/>.
    /// </summary>
    /// <typeparam name="TValue">The type of the successful result payload.</typeparam>
    /// <param name="result">The result instance to convert.</param>
    /// <param name="messageSelector">An optional selector function to extract human-readable text for the tool response content.</param>
    /// <returns>A populated <see cref="CallToolResult"/> representing either success with structured content or failure.</returns>
    public static CallToolResult ToCallToolResult<TValue>(
        this Result<TValue> result,
        Func<TValue, string>? messageSelector = null)
    {
        if (result.IsFailure)
        {
            return new CallToolResult
            {
                IsError = true,
                Content = [new TextContentBlock { Text = result.Error.Message }]
            };
        }

        var message = messageSelector?.Invoke(result.Value);
        return new CallToolResult
        {
            IsError = false,
            StructuredContent = JsonSerializer.SerializeToElement(result.Value),
            Content = message is not null ? [new TextContentBlock { Text = message }] : []
        };
    }

    /// <summary>
    /// Converts a typed <see cref="Result{TValue}"/> into a token-efficient Markdown-only MCP <see cref="CallToolResult"/> without structured JSON duplication.
    /// </summary>
    /// <typeparam name="TValue">The type of the successful result payload.</typeparam>
    /// <param name="result">The result instance to convert.</param>
    /// <param name="markdownFormatter">The formatter function that converts the successful payload into compact Markdown.</param>
    /// <returns>A populated <see cref="CallToolResult"/> containing either Markdown text or error details.</returns>
    public static CallToolResult ToMarkdownToolResult<TValue>(
        this Result<TValue> result,
        Func<TValue, string> markdownFormatter)
    {
        if (result.IsFailure)
        {
            return new CallToolResult
            {
                IsError = true,
                Content = [new TextContentBlock { Text = result.Error.Message }]
            };
        }

        return new CallToolResult
        {
            IsError = false,
            Content = [new TextContentBlock { Text = markdownFormatter(result.Value) }]
        };
    }

    /// <summary>
    /// Converts a parameterless <see cref="Result"/> into an MCP <see cref="CallToolResult"/>.
    /// </summary>
    /// <param name="result">The result instance to convert.</param>
    /// <param name="successMessage">An optional human-readable message to include when the operation succeeds.</param>
    /// <returns>A populated <see cref="CallToolResult"/> representing either success or failure.</returns>
    public static CallToolResult ToCallToolResult(
        this Result result,
        string? successMessage = null)
    {
        if (result.IsFailure)
        {
            return new CallToolResult
            {
                IsError = true,
                Content = [new TextContentBlock { Text = result.Error.Message }]
            };
        }

        return new CallToolResult
        {
            IsError = false,
            Content = successMessage is not null ? [new TextContentBlock { Text = successMessage }] : []
        };
    }
}
