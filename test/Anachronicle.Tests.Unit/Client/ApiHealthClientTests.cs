using System.Net;
using System.Text;
using Anachronicle.Client;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Client;

public class ApiHealthClientTests
{
    private sealed class MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responseFactory(request));
    }

    [Fact]
    public async Task GetStatusAsync_WhenApiReturns200_ReturnsSuccessWithHealthStatus()
    {
        const string json = """
        {
            "status": "Healthy",
            "version": "0.1.0",
            "server": "Anachronicle",
            "databaseHealthy": true,
            "mcpTransport": "Streamable HTTP (/mcp)",
            "timestampUtc": "2026-12-13T12:00:00Z"
        }
        """;

        var handler = new MockHttpMessageHandler(req =>
        {
            req.RequestUri!.PathAndQuery.Should().Be("/api/v1/health/status");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new ApiHealthClient(httpClient, NullLogger<ApiHealthClient>.Instance);

        var result = await client.GetStatusAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("Healthy");
        result.Value.DatabaseHealthy.Should().BeTrue();
        result.Value.Server.Should().Be("Anachronicle");
    }

    [Fact]
    public async Task GetStatusAsync_WhenHttpRequestThrows_ReturnsFailure()
    {
        var handler = new MockHttpMessageHandler(_ => throw new HttpRequestException("Connection refused"));

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new ApiHealthClient(httpClient, NullLogger<ApiHealthClient>.Instance);

        var result = await client.GetStatusAsync();

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().BeNull();
        result.ErrorMessage.Should().Contain("Connection refused");
    }
}
