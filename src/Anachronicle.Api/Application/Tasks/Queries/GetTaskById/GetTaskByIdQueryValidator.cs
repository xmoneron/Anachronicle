using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Validator for <see cref="GetTaskByIdQuery"/> using FluentValidation.
/// </summary>
public class GetTaskByIdQueryValidator : AbstractValidator<GetTaskByIdQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskByIdQueryValidator"/> class.
    /// </summary>
    public GetTaskByIdQueryValidator()
    {
    }
}
