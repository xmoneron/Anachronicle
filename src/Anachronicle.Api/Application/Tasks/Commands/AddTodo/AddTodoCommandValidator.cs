using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.AddTodo;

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
    }
}
