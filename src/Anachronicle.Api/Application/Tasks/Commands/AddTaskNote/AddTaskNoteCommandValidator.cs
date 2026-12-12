using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;

/// <summary>
/// Validator for <see cref="AddTaskNoteCommand"/>.
/// </summary>
public class AddTaskNoteCommandValidator : AbstractValidator<AddTaskNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddTaskNoteCommandValidator"/> class.
    /// </summary>
    public AddTaskNoteCommandValidator()
    {
    }
}
