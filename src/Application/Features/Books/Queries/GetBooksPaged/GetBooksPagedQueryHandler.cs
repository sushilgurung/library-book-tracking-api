using Application.Common.Pagination;
using Application.Common.Results;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Books.Queries.GetBooksPaged;

/// <summary>
/// Handles queries for retrieving a paged list of books based on specified filter criteria such as ISBN and title.
/// </summary>
/// <remarks>This handler processes requests to fetch books in a paginated format, applying optional filters for
/// ISBN and title. It returns results as a paged collection of book data transfer objects, including availability and
/// current checkout information. Logging is performed for operational and diagnostic purposes. This handler is
/// typically used in scenarios where efficient, filtered, and paginated access to book data is required, such as in
/// library management systems.</remarks>
public class GetBooksPagedQueryHandler : IRequestHandler<GetBooksPagedQuery, Result<PagedResult<BookDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GetBooksPagedQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the GetBooksPagedQueryHandler class with the specified database context and
    /// logger.
    /// </summary>
    /// <param name="context">The application database context used to access and query book data.</param>
    /// <param name="logger">The logger instance used to record operational and diagnostic information for this handler.</param>
    public GetBooksPagedQueryHandler(
        IApplicationDbContext context,
        ILogger<GetBooksPagedQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }
    /// <summary>
    /// Handles a paged query to retrieve books that match the specified filters, returning a paged result of book data
    /// transfer objects.
    /// </summary>
    /// <remarks>The method applies filtering based on ISBN and title, and returns results in a paged format
    /// ordered by title. If no books match the filters, an empty paged result is returned. Unexpected errors are
    /// captured and returned as a failure result.</remarks>
    /// <param name="request">The query containing filter criteria such as ISBN, title, and pagination parameters. Must not be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a Result wrapping a PagedResult of
    /// BookDto objects that match the query filters. If no books are found, the result contains an empty page.</returns>
    public async Task<Result<PagedResult<BookDto>>> Handle(GetBooksPagedQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting {FunctionName} with ISBN: {ISBN}, Title: {Title}, PageNumber: {PageNumber}, PageSize: {PageSize}", 
                nameof(GetBooksPagedQueryHandler), 
                request.ISBN,
                request.Title,
                request.ValidatedPageNumber,
                request.ValidatedPageSize);

            IQueryable<BookDto> bookQuery =
                from b in _context.Books
                where
                (
                    (string.IsNullOrWhiteSpace(request.ISBN) || b.ISBN.Contains(request.ISBN)) &&
                    (string.IsNullOrWhiteSpace(request.Title) || b.Title.Contains(request.Title))
                )
                select new BookDto
                {
                    Id = b.Id,
                    ISBN = b.ISBN,
                    Title = b.Title,
                    Author = b.Author,
                    PublicationYear = b.PublicationYear,
                    IsAvailable = b.Copies.Any(copy => !copy.Checkouts.Any(checkout => checkout.ReturnDate == null)),
                    AvailableBooks = b.Copies.Count(copy => !copy.Checkouts.Any(checkout => checkout.ReturnDate == null))
                };

            var totalCount = await bookQuery.CountAsync(cancellationToken);

            if (totalCount == 0)
            {
                _logger.LogInformation("No books found matching the filters");
                return Result.Success(PagedResult<BookDto>.Empty(request.ValidatedPageNumber, request.ValidatedPageSize));
            }

            var bookDtos = await bookQuery
                .OrderBy(b => b.Title)
                .Skip(request.Skip)
                .Take(request.ValidatedPageSize)
                .ToListAsync(cancellationToken);

            var pagedResult = PagedResult<BookDto>.Create(
                bookDtos,
                request.ValidatedPageNumber,
                request.ValidatedPageSize,
                totalCount);

            _logger.LogInformation(
                "Retrieved {Count}/{TotalCount} books (Page {PageNumber}/{TotalPages})",
                pagedResult.Items.Count,
                pagedResult.TotalCount,
                pagedResult.PageNumber,
                pagedResult.TotalPages);

            return Result.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in {FunctionName}. Error: {ErrorMessage}", 
                nameof(GetBooksPagedQueryHandler), 
                ex.Message);
            return Result.Failure<PagedResult<BookDto>>(new Error(
                "Books.UnexpectedError",
                "An unexpected error occurred while retrieving books",
                ErrorType.Failure));
        }
    }
}
