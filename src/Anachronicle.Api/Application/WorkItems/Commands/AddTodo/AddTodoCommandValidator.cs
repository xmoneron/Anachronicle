using Anachronicle.Api.Application.WorkItems.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Commands.AddTodo;

/// <summary>
/// Validator for <see cref="AddTodoCommand"/>.
/// </summary>
public class AddTodoCommandValidator : AbstractValidator<AddTodoCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddTodoCommandValidator"/> class.
    /// </summary>
    public AddTodoCommandValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Todo description is required and cannot be empty.");
    }
}
