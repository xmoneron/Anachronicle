using Anachronicle.Api.Application.WorkItems.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;

/// <summary>
/// Validator for <see cref="UpdateWorkItemContextCommand"/>.
/// </summary>
public class UpdateWorkItemContextCommandValidator : AbstractValidator<UpdateWorkItemContextCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWorkItemContextCommandValidator"/> class.
    /// </summary>
    public UpdateWorkItemContextCommandValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();

        RuleFor(x => x.ContextSummary)
            .NotEmpty()
            .WithMessage("Context summary is required and cannot be empty.");
    }
}
