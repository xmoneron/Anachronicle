namespace Anachronicle.Tests.Unit.Mcp;

using Anachronicle.Api.Mcp.Tools;
using FluentAssertions;
using Xunit;

public class DiagnosticToolsTests
{
    [Fact]
    public void Ping_WhenCalled_ReturnsSuccessAndServerInfo()
    {
        // Arrange
        var tools = new DiagnosticTools();

        // Act
        var result = tools.Ping();

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("ok");
        result.Server.Should().Be("Anachronicle");
        result.Version.Should().Be("0.1.0");
        result.TimestampUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }
}
