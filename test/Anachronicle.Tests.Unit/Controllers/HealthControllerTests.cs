using Anachronicle.Api.Controllers;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Contracts.Health;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Anachronicle.Tests.Unit.Controllers;

/// <summary>
/// Unit tests verifying deterministic timestamping and health status reporting in <see cref="HealthController"/>.
/// </summary>
public class HealthControllerTests
{
    [Fact]
    public async Task GetStatus_WhenCalled_UsesInjectedTimeProviderForTimestamp()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        using var dbContext = new AnachronicleDbContext(options);
        var fixedNow = new DateTimeOffset(2026, 12, 13, 12, 15, 0, TimeSpan.Zero);
        var controller = new HealthController(
            dbContext,
            new FakeTimeProvider(fixedNow),
            NullLogger<HealthController>.Instance);

        // Act
        var actionResult = await controller.GetStatus();

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var payload = okResult.Value.Should().BeOfType<HealthStatusDto>().Subject;
        payload.Status.Should().Be("Healthy");
        payload.DatabaseHealthy.Should().BeTrue();
        payload.TimestampUtc.Should().Be(fixedNow);
    }
}
