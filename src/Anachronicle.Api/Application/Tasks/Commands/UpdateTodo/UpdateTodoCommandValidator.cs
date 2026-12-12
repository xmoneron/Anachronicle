using Anachronicle.Api.Application.Tasks.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;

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
        RuleFor(x => x.TaskId).MustBeValidTaskId();

        RuleFor(x => x.TodoId)
            .GreaterThan(0)
            .WithMessage("Todo identifier must be greater than zero.");
    }
}
