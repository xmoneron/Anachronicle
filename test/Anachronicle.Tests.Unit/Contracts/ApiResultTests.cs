using System.Net;
using Anachronicle.Client;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Contracts;

public class ApiResultTests
{
    [Fact]
    public void Success_WithPayload_SetsIsSuccessAndValue()
    {
        var result = ApiResult<string>.Success("WRK-1");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("WRK-1");
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        result.IsNotFound.Should().BeFalse();
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void Failure_WithNotFound_SetsIsNotFoundTrue()
    {
        var result = ApiResult<string>.Failure("Not found", HttpStatusCode.NotFound);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
        result.IsNotFound.Should().BeTrue();
        result.ErrorMessage.Should().Be("Not found");
    }
}
