namespace Application.Common.Results;

/// <summary>
/// Represents a validation error containing multiple individual field errors.
/// </summary>
public sealed record ValidationError : Error
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationError"/> record.
    /// </summary>
    /// <param name="errors">The collection of field validation errors.</param>
    public ValidationError(FieldValidationError[] errors)
        : base(
            "Validation.General",
            "One or more validation errors occurred",
            ErrorType.Validation)
    {
        Errors = errors;
    }

    /// <summary>Gets the collection of individual field validation errors.</summary>
    public FieldValidationError[] Errors { get; }
}
