using Anachronicle.Api.Common.Results;
using FluentValidation;
using Mediator;

namespace Anachronicle.Api.Common.Behaviors;

/// <summary>
/// Pipeline behavior that automatically validates incoming messages using registered FluentValidation validators.
/// </summary>
/// <typeparam name="TMessage">The type of the message being handled.</typeparam>
/// <typeparam name="TResponse">The type of the response expected from the message handler.</typeparam>
public sealed class ValidationBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly IEnumerable<IValidator<TMessage>> _validators;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationBehavior{TMessage, TResponse}"/> class.
    /// </summary>
    /// <param name="validators">The collection of validators registered for the message type.</param>
    public ValidationBehavior(IEnumerable<IValidator<TMessage>> validators)
    {
        _validators = validators;
    }

    /// <summary>
    /// Handles the message by executing validation before passing control to the next delegate in the pipeline.
    /// </summary>
    /// <param name="message">The message to validate and process.</param>
    /// <param name="next">The delegate to invoke the next behavior or handler in the pipeline.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>The result of the operation, or a validation failure result if validation rules are violated.</returns>
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next(message, cancellationToken);
        }

        var responseType = typeof(TResponse);
        var isResultType = responseType == typeof(Result) ||
                           (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>));

        if (!isResultType)
        {
            return await next(message, cancellationToken);
        }

        var context = new ValidationContext<TMessage>(message);
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count != 0)
        {
            var firstError = failures[0];
            var error = Error.Validation("Validation.Failed", firstError.ErrorMessage);
            return ResultFactory.CreateFailure<TResponse>(error);
        }

        return await next(message, cancellationToken);
    }
}
