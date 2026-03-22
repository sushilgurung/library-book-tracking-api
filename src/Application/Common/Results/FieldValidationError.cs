namespace Application.Common.Results;

/// <summary>
/// Represents a field-specific validation error with detailed information.
/// </summary>
/// <param name="Field">The name of the field that failed validation (camelCase).</param>
/// <param name="Code">The error code (typically PascalCase property name).</param>
/// <param name="Description">The human-readable error message.</param>
public sealed record FieldValidationError(
    string Field,
    string Code,
    string Description);
