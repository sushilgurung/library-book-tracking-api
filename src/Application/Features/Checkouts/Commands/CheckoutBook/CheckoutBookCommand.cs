using Application.Common.Results;
using MediatR;

namespace Application.Features.Checkouts.Commands.CheckoutBook;

/// <summary>
/// Command to checkout a book.
/// </summary>
public record CheckoutBookCommand(string ISBN, Guid MemberId) : IRequest<Result<CheckoutBookResponse>>;

/// <summary>
/// Represents the result of a successful book checkout operation, including details about the transaction, the book,
/// and the member.
/// </summary>
/// <remarks>This class is typically returned by library management APIs to provide information about a completed
/// checkout. All properties are populated with the relevant data for the transaction. The values are intended for
/// display, auditing, or further processing by client applications.</remarks>
public class CheckoutBookResponse
{
    /// <summary>
    /// Gets or sets the unique identifier for the checkout transaction.
    /// </summary>
    public int CheckoutId { get; set; }
    /// <summary>
    /// Gets or sets the International Standard Book Number (ISBN) for the book.
    /// </summary>
    public string ISBN { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the unique identifier for the member.
    /// </summary>
    public Guid MemberId { get; set; }
    /// <summary>
    /// Gets or sets the date and time when the item was checked out.
    /// </summary>
    public DateTime CheckoutDate { get; set; }
    /// <summary>
    /// Gets or sets the date by which the item is expected to be completed.
    /// </summary>
    public DateTime DueDate { get; set; }
}
