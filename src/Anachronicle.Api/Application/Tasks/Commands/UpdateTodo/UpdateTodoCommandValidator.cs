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
    }
}
