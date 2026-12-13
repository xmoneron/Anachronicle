using Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;
using Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests verifying validation rules for <see cref="AddWorkItemNoteCommandValidator"/> and <see cref="GetWorkItemNotesQueryValidator"/>.
/// </summary>
public class WorkItemNotesValidatorsTests
{
    [Theory]
    [InlineData("", "Content", null, false)]
    [InlineData("WRK-1", "", null, false)]
    [InlineData("WRK-1", "   ", null, false)]
    [InlineData("WRK-1", "Valid note", null, true)]
    [InlineData("WRK-1", "Valid note", "Agent", true)]
    public void AddWorkItemNoteValidator_ValidatesWorkItemIdContentAndAuthor(
        string taskId,
        string content,
        string? author,
        bool expectedValid)
    {
        var validator = new AddWorkItemNoteCommandValidator();
        var result = validator.Validate(new AddWorkItemNoteCommand(taskId, content, author));
        result.IsValid.Should().Be(expectedValid);
    }

    [Fact]
    public void AddWorkItemNoteValidator_WhenAuthorExceeds100Chars_FailsValidation()
    {
        var validator = new AddWorkItemNoteCommandValidator();
        var result = validator.Validate(new AddWorkItemNoteCommand("WRK-1", "Note", new string('a', 101)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddWorkItemNoteValidator_WhenTrimmedAuthorIs100Chars_PassesValidation()
    {
        var validator = new AddWorkItemNoteCommandValidator();
        var paddedAuthor = "  " + new string('a', 100) + "  ";
        var result = validator.Validate(new AddWorkItemNoteCommand("WRK-1", "Note", paddedAuthor));
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("INVALID", null, null, false)]
    [InlineData("WRK-1", 0, null, false)]
    [InlineData("WRK-1", 101, null, false)]
    [InlineData("WRK-1", 10, -1, false)]
    [InlineData("WRK-1", null, 5, false)]
    [InlineData("WRK-1", null, 0, true)]
    [InlineData("WRK-1", null, null, true)]
    [InlineData("WRK-1", 20, 0, true)]
    [InlineData("WRK-1", 100, 40, true)]
    public void GetWorkItemNotesValidator_ValidatesPaginationBounds(
        string taskId,
        int? limit,
        int? offset,
        bool expectedValid)
    {
        var validator = new GetWorkItemNotesQueryValidator();
        var result = validator.Validate(new GetWorkItemNotesQuery(taskId, limit, offset));
        result.IsValid.Should().Be(expectedValid);
    }
}
