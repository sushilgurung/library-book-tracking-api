using System.Text.Json.Serialization;
using Swashbuckle.AspNetCore.Annotations;

namespace Application.Common.Pagination;

/// <summary>
/// Base class for paginated requests.
/// </summary>
public abstract record PaginationRequest
{
    private const int MaxPageSize = 100;
    private const int DefaultPageSize = 10;

    /// <summary>
    /// Gets or sets the page number (1-based).
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>
    /// Gets the validated page number (minimum 1).
    /// </summary>
    [JsonIgnore]
    [SwaggerIgnore]
    public int ValidatedPageNumber => PageNumber < 1 ? 1 : PageNumber;

    /// <summary>
    /// Gets the validated page size (minimum 1, maximum 100).
    /// </summary>
    [JsonIgnore]
    [SwaggerIgnore]
    public int ValidatedPageSize
    {
        get
        {
            if (PageSize < 1) return DefaultPageSize;
            if (PageSize > MaxPageSize) return MaxPageSize;
            return PageSize;
        }
    }

    /// <summary>
    /// Gets the number of items to skip.
    /// </summary>
    [JsonIgnore]
    [SwaggerIgnore]
    public int Skip => (ValidatedPageNumber - 1) * ValidatedPageSize;
}
