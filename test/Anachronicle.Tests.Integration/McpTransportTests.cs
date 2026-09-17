namespace Anachronicle.Tests.Integration;

using System.Net;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Xunit;

public class McpTransportIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public McpTransportIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task McpEndpoint_Get_IsReachableAndDoesNotReturnNotFound()
    {
        // Act - Request the MCP transport endpoint
        var response = await _client.GetAsync("/mcp");

        // Assert - Endpoint is mapped and responds (status should not be 404 Not Found)
        response.StatusCode.Should().NotBe(HttpStatusCode.NotFound);
    }
}
