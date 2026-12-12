using Anachronicle.Api.Application.Tasks.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;

/// <summary>
/// Validator for <see cref="UpdateTaskContextCommand"/>.
/// </summary>
public class UpdateTaskContextCommandValidator : AbstractValidator<UpdateTaskContextCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskContextCommandValidator"/> class.
    /// </summary>
    public UpdateTaskContextCommandValidator()
    {
        RuleFor(x => x.TaskId).MustBeValidTaskId();

        RuleFor(x => x.ContextSummary)
            .NotEmpty()
            .WithMessage("Context summary is required and cannot be empty.");
    }
}
