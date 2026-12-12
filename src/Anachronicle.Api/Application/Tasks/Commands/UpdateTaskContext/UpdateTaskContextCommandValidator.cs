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
    }
}
