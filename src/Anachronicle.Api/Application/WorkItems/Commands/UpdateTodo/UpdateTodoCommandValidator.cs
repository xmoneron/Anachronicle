using Anachronicle.Api.Application.WorkItems.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;

/// <summary>
/// Validator for <see cref="UpdateTodoCommand"/>.
/// </summary>
public class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTodoCommandValidator"/> class.
    /// </summary>
    public UpdateTodoCommandValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();

        RuleFor(x => x.TodoId)
            .GreaterThan(0)
            .WithMessage("Todo identifier must be greater than zero.");
    }
}
