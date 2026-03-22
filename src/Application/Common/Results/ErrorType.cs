namespace Application.Common.Results;

/// <summary>
/// Defines the category of an error for HTTP status code mapping.
/// </summary>
public enum ErrorType
{
    /// <summary>A general failure (500 Internal Server Error).</summary>
    Failure = 0,
    /// <summary>Validation error (400 Bad Request).</summary>
    Validation = 1,
    /// <summary>Problem error (400 Bad Request).</summary>
    Problem = 2,
    /// <summary>Resource not found (404 Not Found).</summary>
    NotFound = 3,
    /// <summary>Resource conflict (409 Conflict).</summary>
    Conflict = 4,
    /// <summary>Unauthorized access (401 Unauthorized).</summary>
    Unauthorized = 5,
    /// <summary>Forbidden access (403 Forbidden).</summary>
    Forbidden = 6
}
