using Application.Common.Results;
using Application.Localization;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Application.Behaviors;

/// <summary>
/// Runs every <see cref="IValidator{T}"/> registered for the request before its handler.
/// On failure it returns a validation <see cref="Result"/> (HTTP 400) instead of throwing,
/// and the handler is not called.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    IStringLocalizer localizer)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorList = validators as IValidator<TRequest>[] ?? validators.ToArray();
        if (validatorList.Length == 0)
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        // Sequential on purpose: validators share one context, which is not thread-safe.
        foreach (var validator in validatorList)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
            return await next(cancellationToken);

        var fieldErrors = failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).Distinct().ToArray());

        var error = Error.Validation(localizer[MessageKeys.Common.ValidationFailed], fieldErrors);

        var createFailure = FailedResult<TResponse>.Create
            ?? throw new InvalidOperationException(
                $"{typeof(TRequest).Name} has validators but returns {typeof(TResponse).Name}. " +
                "Requests that are validated must return Result or Result<T>.");

        return createFailure(error);
    }
}

/// <summary>Builds a failed <see cref="Result"/> or <see cref="Result{T}"/> for a response type known only as a generic argument.</summary>
internal static class FailedResult<TResponse>
{
    /// <summary>Null when <typeparamref name="TResponse"/> is not a result type.</summary>
    public static readonly Func<Error, TResponse>? Create = Build();

    private static Func<Error, TResponse>? Build()
    {
        var type = typeof(TResponse);

        if (type == typeof(Result))
            return error => (TResponse)(object)Result.Failure(error);

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var failure = typeof(Result)
                .GetMethod(nameof(Result.Failure), genericParameterCount: 1, [typeof(Error)])!
                .MakeGenericMethod(type.GetGenericArguments()[0]);

            return error => (TResponse)failure.Invoke(null, [error])!;
        }

        return null;
    }
}
