using Application.Common.Results;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Application.Behaviors;

/// <summary>
/// Pipeline behavior that validates requests using FluentValidation before invoking handlers.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
internal sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationBehavior{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="validators">The validators registered for the request type.</param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <summary>
    /// Validates the request and either returns a validation failure result or invokes the next handler.
    /// </summary>
    /// <param name="request">The incoming request to validate.</param>
    /// <param name="next">The delegate that invokes the next pipeline step.</param>
    /// <param name="cancellationToken">A token used to cancel asynchronous operations.</param>
    /// <returns>The handler result, or a validation failure result when validation fails.</returns>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        ValidationResult[] validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        List<ValidationFailure> failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count > 0)
        {
            return CreateValidationResult(failures);
        }

        return await next();
    }

    /// <summary>
    /// Creates a failed response containing grouped validation errors.
    /// </summary>
    /// <param name="failures">The FluentValidation failures.</param>
    /// <returns>A failed response matching <typeparamref name="TResponse"/>.</returns>
    private static TResponse CreateValidationResult(List<ValidationFailure> failures)
    {
        FieldValidationError[] errors = failures
            .Select(MapToFieldValidationError)
            .ToArray();

        ValidationError validationError = new(errors);

        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            Type valueType = typeof(TResponse).GetGenericArguments()[0];
            System.Reflection.MethodInfo? failureMethod = typeof(Result)
                .GetMethods()
                .FirstOrDefault(m => m.Name == "Failure" && m.IsGenericMethod && m.GetParameters().Length == 1);

            if (failureMethod is not null)
            {
                System.Reflection.MethodInfo genericMethod = failureMethod.MakeGenericMethod(valueType);
                object? result = genericMethod.Invoke(null, [validationError]);
                return (TResponse)result!;
            }
        }

        return (TResponse)(object)Result.Failure(validationError);
    }

    /// <summary>
    /// Maps a FluentValidation failure to a field-level validation error.
    /// </summary>
    /// <param name="failure">The validation failure to map.</param>
    /// <returns>A field validation error entry.</returns>
    private static FieldValidationError MapToFieldValidationError(ValidationFailure failure)
    {
        string field = ToCamelCase(failure.PropertyName);
        string code = ToPascalCase(failure.PropertyName);
        string description = failure.ErrorMessage;

        return new FieldValidationError(field, code, description);
    }

    /// <summary>
    /// Converts a property path to camelCase, including nested segments.
    /// </summary>
    /// <param name="propertyName">The source property path.</param>
    /// <returns>The camelCase property path.</returns>
    private static string ToCamelCase(string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return propertyName;

        string[] parts = propertyName.Split('.');
        for (int i = 0; i < parts.Length; i++)
        {
            if (!string.IsNullOrEmpty(parts[i]))
            {
                parts[i] = char.ToLowerInvariant(parts[i][0]) + parts[i][1..];
            }
        }

        return string.Join(".", parts);
    }

    /// <summary>
    /// Converts a property path to a PascalCase code using the final segment.
    /// </summary>
    /// <param name="propertyName">The source property path.</param>
    /// <returns>The PascalCase code.</returns>
    private static string ToPascalCase(string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return propertyName;

        int lastDotIndex = propertyName.LastIndexOf('.');
        if (lastDotIndex >= 0 && lastDotIndex < propertyName.Length - 1)
        {
            propertyName = propertyName[(lastDotIndex + 1)..];
        }

        return char.ToUpperInvariant(propertyName[0]) + propertyName[1..];
    }
}
