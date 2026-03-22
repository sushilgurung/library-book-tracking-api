using Application.Common.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Checkouts.Commands.CheckoutBook;

/// <summary>
/// Provides validation rules for the CheckoutBookCommand to ensure that the command contains valid and existing book
/// and member information before processing a book checkout.
/// </summary>
/// <remarks>This validator checks that the ISBN is present, does not exceed 20 characters, is in a valid format,
/// and corresponds to an existing book. It also verifies that the MemberId is provided and matches an existing member
/// in the system. Use this validator to enforce business rules and data integrity when handling book checkout
/// operations.</remarks>
public class CheckoutBookCommandValidator : AbstractValidator<CheckoutBookCommand>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the CheckoutBookCommandValidator class with the specified database context and
    /// configures validation rules for checking out a book.
    /// </summary>
    /// <remarks>The validator enforces that the ISBN is required, does not exceed 20 characters, is in a
    /// valid format, and corresponds to an existing book. It also ensures that the MemberId is provided and refers to
    /// an existing member.</remarks>
    /// <param name="context">The application database context used to verify the existence of books and members during validation. Cannot be
    /// null.</param>
    public CheckoutBookCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.ISBN)
            .NotEmpty().WithMessage("ISBN is required.")
            .MaximumLength(20).WithMessage("ISBN cannot exceed 20 characters.")
            .Must(ISBNValidator.IsValidISBN).WithMessage("ISBN must be a valid format (10 or 13 digits, hyphens allowed).")
            .MustAsync(BookExistsAsync).WithMessage("Book with ISBN '{PropertyValue}' not found.");

        RuleFor(x => x.MemberId)
            .NotEmpty().WithMessage("Member ID is required.")
            .MustAsync(MemberExistsAsync).WithMessage("Member with ID '{PropertyValue}' not found.");
    }

    /// <summary>
    /// Asynchronously determines whether a book with the specified ISBN exists in the data store.
    /// </summary>
    /// <param name="isbn">The International Standard Book Number (ISBN) to search for. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains <see langword="true"/> if a book
    /// with the specified ISBN exists; otherwise, <see langword="false"/>.</returns>
    private async Task<bool> BookExistsAsync(string isbn, CancellationToken cancellationToken)
    {
        return await _context.Books.AnyAsync(b => b.ISBN == isbn, cancellationToken);
    }
    /// <summary>
    /// Asynchronously determines whether a member with the specified identifier exists in the data store.
    /// </summary>
    /// <param name="memberId">The unique identifier of the member to check for existence.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains <see langword="true"/> if a member
    /// with the specified identifier exists; otherwise, <see langword="false"/>.</returns>
    private async Task<bool> MemberExistsAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await _context.Members.AnyAsync(m => m.Id == memberId, cancellationToken);
    }
}
