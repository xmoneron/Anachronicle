using Anachronicle.Api.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Anachronicle.Tests.Unit.Controllers;

/// <summary>
/// Unit tests verifying skill archive path-traversal protection in <see cref="SkillsController"/>.
/// </summary>
public class SkillsControllerTests
{
    [Theory]
    [InlineData("..")]
    [InlineData("../other")]
    [InlineData("a/b")]
    [InlineData(@"a\b")]
    [InlineData("   ")]
    public void DownloadSkillArchive_WhenSkillNameIsInvalid_ReturnsBadRequest(string skillName)
    {
        // Arrange
        var controller = new SkillsController();

        // Act
        var result = controller.DownloadSkillArchive(skillName);

        // Assert
        result.Should().BeOfType<BadRequestResult>();
    }
}
