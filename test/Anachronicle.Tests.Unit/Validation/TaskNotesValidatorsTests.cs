using Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;
using Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests verifying validation rules for <see cref="AddTaskNoteCommandValidator"/> and <see cref="GetTaskNotesQueryValidator"/>.
/// </summary>
public class TaskNotesValidatorsTests
{
    [Theory]
    [InlineData("", "Content", null, false)]
    [InlineData("TSK-1", "", null, false)]
    [InlineData("TSK-1", "   ", null, false)]
    [InlineData("TSK-1", "Valid note", null, true)]
    [InlineData("TSK-1", "Valid note", "Agent", true)]
    public void AddTaskNoteValidator_ValidatesTaskIdContentAndAuthor(
        string taskId,
        string content,
        string? author,
        bool expectedValid)
    {
        var validator = new AddTaskNoteCommandValidator();
        var result = validator.Validate(new AddTaskNoteCommand(taskId, content, author));
        result.IsValid.Should().Be(expectedValid);
    }

    [Fact]
    public void AddTaskNoteValidator_WhenAuthorExceeds100Chars_FailsValidation()
    {
        var validator = new AddTaskNoteCommandValidator();
        var result = validator.Validate(new AddTaskNoteCommand("TSK-1", "Note", new string('a', 101)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddTaskNoteValidator_WhenTrimmedAuthorIs100Chars_PassesValidation()
    {
        var validator = new AddTaskNoteCommandValidator();
        var paddedAuthor = "  " + new string('a', 100) + "  ";
        var result = validator.Validate(new AddTaskNoteCommand("TSK-1", "Note", paddedAuthor));
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("INVALID", null, null, false)]
    [InlineData("TSK-1", 0, null, false)]
    [InlineData("TSK-1", 101, null, false)]
    [InlineData("TSK-1", 10, -1, false)]
    [InlineData("TSK-1", null, 5, false)]
    [InlineData("TSK-1", null, 0, true)]
    [InlineData("TSK-1", null, null, true)]
    [InlineData("TSK-1", 20, 0, true)]
    [InlineData("TSK-1", 100, 40, true)]
    public void GetTaskNotesValidator_ValidatesPaginationBounds(
        string taskId,
        int? limit,
        int? offset,
        bool expectedValid)
    {
        var validator = new GetTaskNotesQueryValidator();
        var result = validator.Validate(new GetTaskNotesQuery(taskId, limit, offset));
        result.IsValid.Should().Be(expectedValid);
    }
}
