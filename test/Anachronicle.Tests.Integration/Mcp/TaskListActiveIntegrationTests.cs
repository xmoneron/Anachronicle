using Anachronicle.Tests.Integration.Infrastructure;
using Xunit;

namespace Anachronicle.Tests.Integration.Mcp;

/// <summary>
/// Integration tests verifying the <c>task_list_active</c> MCP tool execution and PostgreSQL querying.
/// </summary>
public class TaskListActiveIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskListActiveIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The test application factory providing the PostgreSQL test container.</param>
    public TaskListActiveIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact(Skip = "Walking skeleton — Step 3")]
    public Task Server_RegistersTaskListActiveMcpTool() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 3")]
    public Task ListActiveTasks_ExcludesCompletedTasksAndOmitsFullContext() => Task.CompletedTask;
}
