using System.ComponentModel;
using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Mcp.Extensions;
using Mediator;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Anachronicle.Api.Mcp.Tools;

/// <summary>
/// Provides Model Context Protocol (MCP) tools for creating, configuring, and tracking tasks.
/// </summary>
[McpServerToolType]
public class TaskTools
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskTools"/> class.
    /// </summary>
    /// <param name="mediator">The mediator instance for dispatching CQRS commands.</param>
    public TaskTools(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Initializes a new task with its objective, context, and initial todo checklist.
    /// </summary>
    /// <param name="command">The task initialization command payload.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="CallToolResult"/> containing either the initialized task payload or error details.</returns>
    [McpServerTool(Name = "task_initialize"), Description("Initializes a new task with its objective, context, and initial todo checklist.")]
    public async Task<CallToolResult> InitializeTask(
        [Description("Task initialization payload.")] TaskInitializeCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToCallToolResult(r => r.Message);
    }
}
