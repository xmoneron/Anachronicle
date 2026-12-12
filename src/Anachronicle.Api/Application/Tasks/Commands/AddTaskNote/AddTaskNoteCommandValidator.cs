using Anachronicle.Api.Application.Tasks.Validation;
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
        RuleFor(x => x.TaskId).MustBeValidTaskId();

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Note content is required and cannot be empty.");

        RuleFor(x => x.Author)
            .Must(author => string.IsNullOrWhiteSpace(author) || author.Trim().Length <= 100)
            .WithMessage("Author name cannot exceed 100 characters.");
    }
}
