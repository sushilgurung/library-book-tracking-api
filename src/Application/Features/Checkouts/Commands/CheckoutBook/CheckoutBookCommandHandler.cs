using Application.Common.Results;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Checkouts.Commands.CheckoutBook;

/// <summary>
/// Handles the command to check out a book to a library member.
/// </summary>
/// <remarks>This handler processes requests to check out a book by verifying the book's availability and the
/// member's existence, then creating a new checkout record. It logs key events and returns a result indicating success
/// or failure. This handler is typically used within a MediatR pipeline in a CQRS-based application.</remarks>
public class CheckoutBookCommandHandler : IRequestHandler<CheckoutBookCommand, Result<CheckoutBookResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CheckoutBookCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the CheckoutBookCommandHandler class with the specified database context and logger.
    /// </summary>
    /// <param name="context">The application database context used to access and modify persistent data.</param>
    /// <param name="logger">The logger used to record operational and error information for this handler.</param>
    public CheckoutBookCommandHandler(
        IApplicationDbContext context,
        ILogger<CheckoutBookCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Processes a request to check out a book to a library member and returns the result of the operation.
    /// </summary>
    /// <remarks>If the specified book is already checked out, the operation fails and returns an error
    /// indicating the book is unavailable. The checkout period is set to 14 days from the current date. Any unexpected
    /// errors during processing will result in a failure result with a general error message.</remarks>
    /// <param name="request">The command containing the ISBN of the book to check out and the identifier of the member performing the
    /// checkout. Must not be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests. Passing a canceled token will attempt to abort the operation.</param>
    /// <returns>A result containing a response with checkout details if the operation succeeds; otherwise, a failure result with
    /// error information.</returns>
    public async Task<Result<CheckoutBookResponse>> Handle(CheckoutBookCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting {FunctionName} with request: {@RequestData}",
                nameof(CheckoutBookCommandHandler),
                new { request.ISBN, request.MemberId });

            var book = await _context.Books
                .FirstAsync(b => b.ISBN == request.ISBN, cancellationToken);

            var availableCopy = await _context.BookCopies
                .Where(copy => copy.BookId == book.Id)
                .Where(copy => !copy.Checkouts.Any(checkout => checkout.ReturnDate == null))
                .OrderBy(copy => copy.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (availableCopy is null)
            {
                _logger.LogWarning("Book {ISBN} is already checked out", request.ISBN);
                return Result.Failure<CheckoutBookResponse>(DomainErrors.Book.AlreadyCheckedOut);
            }

            var member = await _context.Members
                .FirstAsync(m => m.Id == request.MemberId, cancellationToken);

            var checkout = new Checkout
            {
                BookCopyId = availableCopy.Id,
                MemberId = member.Id,
                CheckoutDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14),
                CreatedAt = DateTime.UtcNow
            };

            await _context.Checkouts.AddAsync(checkout);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully checked out book {ISBN} to member {MemberId}. Due date: {DueDate}",
                request.ISBN,
                request.MemberId,
                checkout.DueDate);

            var response = new CheckoutBookResponse
            {
                CheckoutId = checkout.Id,
                ISBN = request.ISBN,
                MemberId = request.MemberId,
                CheckoutDate = checkout.CheckoutDate,
                DueDate = checkout.DueDate
            };

            return Result.Success(response, "Book checked out successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in {FunctionName} for ISBN: {ISBN}, MemberId: {MemberId}. Error: {ErrorMessage}",
                nameof(CheckoutBookCommandHandler),
                request.ISBN,
                request.MemberId,
                ex.Message);
            return Result.Failure<CheckoutBookResponse>(new Error(
                "Checkout.UnexpectedError",
                "An unexpected error occurred while checking out the book",
                ErrorType.Failure));
        }
    }
}
