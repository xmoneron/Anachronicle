using Anachronicle.Api.Application.WorkItems.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;

/// <summary>
/// Validator for <see cref="AddWorkItemNoteCommand"/>.
/// </summary>
public class AddWorkItemNoteCommandValidator : AbstractValidator<AddWorkItemNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddWorkItemNoteCommandValidator"/> class.
    /// </summary>
    public AddWorkItemNoteCommandValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Note content is required and cannot be empty.");

        RuleFor(x => x.Author)
            .Must(author => string.IsNullOrWhiteSpace(author) || author.Trim().Length <= 100)
            .WithMessage("Author name cannot exceed 100 characters.");
    }
}
