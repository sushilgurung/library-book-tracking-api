using Application.Common.Pagination;
using Application.Common.Results;
using Application.DTOs;
using MediatR;

namespace Application.Features.Books.Queries.GetBooksPaged;

/// <summary>
/// Query to get books with pagination and filtering.
/// </summary>
public sealed record GetBooksPagedQuery : PaginationRequest, IRequest<Result<PagedResult<BookDto>>>
{
    /// <summary>
    /// Gets or sets the ISBN filter.
    /// </summary>
    public string? ISBN { get; set; }

    /// <summary>
    /// Gets or sets the book title filter.
    /// </summary>
    public string? Title { get; set; }
}
