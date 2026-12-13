using Anachronicle.Api.Mcp.Tools;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Anachronicle.Tests.Unit.Mcp;

/// <summary>
/// Unit tests verifying diagnostic MCP tool behavior.
/// </summary>
public class DiagnosticToolsTests
{
    [Fact]
    public void Ping_WhenCalled_ReturnsSuccessAndServerInfo()
    {
        // Arrange
        var fixedNow = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);
        var tools = new DiagnosticTools(new FakeTimeProvider(fixedNow));

        // Act
        var result = tools.Ping();

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("ok");
        result.Server.Should().Be("Anachronicle");
        result.Version.Should().Be("0.1.0");
        result.TimestampUtc.Should().Be(fixedNow);
    }
}
