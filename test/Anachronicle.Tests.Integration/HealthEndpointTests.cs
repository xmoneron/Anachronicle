using System.Net;
using System.Text.Json;
using Anachronicle.Tests.Integration.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Integration;

/// <summary>
/// Integration tests verifying the health check endpoints and database status reports.
/// </summary>
public class HealthEndpointIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthEndpointIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RootHealthCheck_Get_ReturnsHealthyStatus200()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Be("Healthy");
    }

    [Fact]
    public async Task ApiHealthEndpoint_Get_ReturnsHealthyStatus200()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Healthy");
    }

    [Fact]
    public async Task ApiHealthStatusEndpoint_Get_ReturnsDetailedStatusWithDatabaseHealthy()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/health/status");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        root.GetProperty("status").GetString().Should().Be("Healthy");
        root.GetProperty("server").GetString().Should().Be("Anachronicle");
        root.GetProperty("version").GetString().Should().Be("0.1.0");
        root.GetProperty("databaseHealthy").GetBoolean().Should().BeTrue();
        root.GetProperty("mcpTransport").GetString().Should().NotBeNullOrWhiteSpace();
    }
}
