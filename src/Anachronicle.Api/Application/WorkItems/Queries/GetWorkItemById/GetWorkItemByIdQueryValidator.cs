using Anachronicle.Api.Application.WorkItems.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;

/// <summary>
/// Validator for <see cref="GetWorkItemByIdQuery"/> using FluentValidation.
/// </summary>
public class GetWorkItemByIdQueryValidator : AbstractValidator<GetWorkItemByIdQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetWorkItemByIdQueryValidator"/> class.
    /// </summary>
    public GetWorkItemByIdQueryValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();
    }
}
