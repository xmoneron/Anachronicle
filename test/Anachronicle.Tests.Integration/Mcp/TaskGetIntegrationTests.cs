using Anachronicle.Tests.Integration.Infrastructure;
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

    [Fact(Skip = "Walking skeleton — Step 3")]
    public Task Server_RegistersTaskGetMcpTool() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 3")]
    public Task GetTask_WithValidId_ReturnsMarkdownWithoutMutatingStatus() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 3")]
    public Task GetTask_WhenTaskIsCompleted_ReturnsFullContext() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 3")]
    public Task GetTask_WhenInvalidOrNotFound_ReturnsErrorResult() => Task.CompletedTask;
}
