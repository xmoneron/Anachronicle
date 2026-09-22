using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace Anachronicle.Api.Common.Results;

/// <summary>
/// Provides high-performance factory methods for creating <see cref="Result"/> and <see cref="Result{TValue}"/> failure instances dynamically.
/// </summary>
public static class ResultFactory
{
    private static readonly ConcurrentDictionary<Type, Func<Error, object>> FailureFactories = new();

    /// <summary>
    /// Creates a failure result of the requested response type containing the specified error.
    /// </summary>
    /// <typeparam name="TResponse">The expected result type (<see cref="Result"/> or <see cref="Result{TValue}"/>).</typeparam>
    /// <param name="error">The failure error information.</param>
    /// <returns>A failed result matching the requested response type.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <typeparamref name="TResponse"/> is not a supported result type.</exception>
    public static TResponse CreateFailure<TResponse>(Error error)
    {
        var targetType = typeof(TResponse);

        if (targetType == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(error);
        }

        var factory = FailureFactories.GetOrAdd(targetType, type =>
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var valueType = type.GetGenericArguments()[0];
                var failureMethod = typeof(Result<>)
                    .MakeGenericType(valueType)
                    .GetMethod(nameof(Result<object>.Failure), BindingFlags.Public | BindingFlags.Static, [typeof(Error)]);

                if (failureMethod is not null)
                {
                    var param = Expression.Parameter(typeof(Error), "error");
                    var call = Expression.Call(failureMethod, param);
                    return Expression.Lambda<Func<Error, object>>(call, param).Compile();
                }
            }

            throw new InvalidOperationException($"Type '{type.FullName}' is not a recognized Result type for failure creation.");
        });

        return (TResponse)factory(error);
    }
}
