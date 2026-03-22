using System.Diagnostics.CodeAnalysis;

namespace Application.Common.Results;

/// <summary>
/// Represents the outcome of an operation that can succeed or fail.
/// </summary>
public class Result
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class.
    /// </summary>
    /// <param name="isSuccess">Whether the result represents success.</param>
    /// <param name="error">The error if the result is a failure.</param>
    /// <param name="message">An optional success message.</param>
    /// <exception cref="ArgumentException">Thrown when success state and error are inconsistent.</exception>
    protected Result(bool isSuccess, Error error, string? message = null)
    {
        if ((isSuccess && error != Error.None) || (!isSuccess && error == Error.None))
        {
            throw new ArgumentException("Invalid error", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
        Message = message;
    }

    /// <summary>Gets a value indicating whether the result is successful.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets a value indicating whether the result is a failure.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Gets the error associated with a failed result.</summary>
    public Error Error { get; }

    /// <summary>Gets the success message.</summary>
    public string? Message { get; }

    /// <summary>Creates a successful result without a value.</summary>
    /// <returns>A successful <see cref="Result"/>.</returns>
    public static Result Success() => new(true, Error.None);

    /// <summary>Creates a successful result without a value but with a message.</summary>
    /// <param name="message">The success message.</param>
    /// <returns>A successful <see cref="Result"/>.</returns>
    public static Result Success(string message) => new(true, Error.None, message);

    /// <summary>
    /// Creates a successful result with a value.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="value">The success value.</param>
    /// <returns>A successful <see cref="Result{TValue}"/>.</returns>
    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);

    /// <summary>
    /// Creates a successful result with a value and a message.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="value">The success value.</param>
    /// <param name="message">The success message.</param>
    /// <returns>A successful <see cref="Result{TValue}"/>.</returns>
    public static Result<TValue> Success<TValue>(TValue value, string message) => 
        new(value, true, Error.None, message);

    /// <summary>
    /// Creates a failed result with an error.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <returns>A failed <see cref="Result"/>.</returns>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>
    /// Creates a failed result with an error.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="error">The error.</param>
    /// <returns>A failed <see cref="Result{TValue}"/>.</returns>
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}

/// <summary>
/// Represents the outcome of an operation that can succeed with a value or fail.
/// </summary>
/// <typeparam name="TValue">The type of the success value.</typeparam>
public class Result<TValue> : Result
{
    private readonly TValue? _value;

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{TValue}"/> class.
    /// </summary>
    /// <param name="value">The success value.</param>
    /// <param name="isSuccess">Whether the result represents success.</param>
    /// <param name="error">The error if the result is a failure.</param>
    /// <param name="message">An optional success message.</param>
    public Result(TValue? value, bool isSuccess, Error error, string? message = null)
        : base(isSuccess, error, message)
    {
        _value = value;
    }

    /// <summary>
    /// Gets the success value. Throws if the result is a failure.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when accessing value of a failed result.</exception>
    [NotNull]
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result can't be accessed.");

    /// <summary>
    /// Implicitly converts a value to a successful result.
    /// </summary>
    /// <param name="value">The value to wrap.</param>
    /// <returns>A successful result if value is not null; otherwise a failure result.</returns>
    public static implicit operator Result<TValue>(TValue? value) =>
        value is not null ? Success(value) : Failure<TValue>(Error.NullValue);
}
