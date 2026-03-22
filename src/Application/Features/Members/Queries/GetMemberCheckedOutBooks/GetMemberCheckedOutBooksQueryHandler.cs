using Application.Common.Results;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Members.Queries.GetMemberCheckedOutBooks;

/// <summary>
/// Handles queries to retrieve the list of books currently checked out by a specific library member.
/// </summary>
/// <remarks>This handler processes a request containing a member identifier and returns a result containing the
/// member's details and their currently checked out books. If the specified member does not exist, the handler returns
/// a failure result. Logging is performed for both successful and unsuccessful operations. This handler is typically
/// used in CQRS-based applications to separate query logic from command logic.</remarks>
public class GetMemberCheckedOutBooksQueryHandler 
    : IRequestHandler<GetMemberCheckedOutBooksQuery, Result<MemberCheckedOutBooksDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GetMemberCheckedOutBooksQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the GetMemberCheckedOutBooksQueryHandler class with the specified database context
    /// and logger.
    /// </summary>
    /// <param name="context">The application database context used to access and query member and book data.</param>
    /// <param name="logger">The logger used to record operational and diagnostic information for this handler.</param>
    public GetMemberCheckedOutBooksQueryHandler(
        IApplicationDbContext context,
        ILogger<GetMemberCheckedOutBooksQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }
    /// <summary>
    /// Handles the retrieval of a member's currently checked out books based on the specified query.
    /// </summary>
    /// <remarks>If the specified member does not exist, the result will indicate failure with a not found
    /// error. The operation includes only books that are currently checked out (i.e., not yet returned).</remarks>
    /// <param name="request">The query containing the member identifier for which to retrieve checked out books. Must not be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A result containing a data transfer object with the member's checked out books if the member is found;
    /// otherwise, a failure result with an appropriate error.</returns>
    public async Task<Result<MemberCheckedOutBooksDto>> Handle(
        GetMemberCheckedOutBooksQuery request, 
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting {FunctionName} with request: {@RequestData}",
                nameof(GetMemberCheckedOutBooksQueryHandler),
                new { request.MemberId });

            var member = await _context.Members
            .Include(m => m.Checkouts.Where(c => c.ReturnDate == null))
            .ThenInclude(c => c.BookCopy)
            .ThenInclude(c => c.Book)
            .FirstOrDefaultAsync(m => m.Id == request.MemberId, cancellationToken);

        if (member == null)
        {
            _logger.LogWarning("Member not found with ID: {MemberId}", request.MemberId);
            return Result.Failure<MemberCheckedOutBooksDto>(DomainErrors.Member.NotFound(request.MemberId));
        }

        var dto = new MemberCheckedOutBooksDto
        {
            MemberId = member.Id,
            MemberName = $"{member.FirstName} {member.LastName}",
            CheckedOutBooks = member.Checkouts.Select(checkout => new CheckedOutBookDto
            {
                CheckoutId = checkout.Id,
                BookId = checkout.BookCopy.BookId,
                ISBN = checkout.BookCopy.Book.ISBN,
                Title = checkout.BookCopy.Book.Title,
                Author = checkout.BookCopy.Book.Author,
                CheckoutDate = checkout.CheckoutDate,
                DueDate = checkout.DueDate
            }).ToList()
        };

        _logger.LogInformation("Retrieved {BookCount} checked out books for member {MemberId}",
            dto.CheckedOutBooks.Count,
            request.MemberId);

        return Result.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in {FunctionName} for MemberId: {MemberId}. Error: {ErrorMessage}",
                nameof(GetMemberCheckedOutBooksQueryHandler),
                request.MemberId,
                ex.Message);
            return Result.Failure<MemberCheckedOutBooksDto>(new Error(
                "Members.UnexpectedError",
                "An unexpected error occurred while retrieving member's checked out books",
                ErrorType.Failure));
        }
    }
}
