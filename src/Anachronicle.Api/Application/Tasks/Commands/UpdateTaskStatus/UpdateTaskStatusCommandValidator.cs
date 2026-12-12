using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;

/// <summary>
/// Validator for <see cref="UpdateTaskStatusCommand"/>.
/// </summary>
public class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskStatusCommandValidator"/> class.
    /// </summary>
    public UpdateTaskStatusCommandValidator()
    {
    }
}
