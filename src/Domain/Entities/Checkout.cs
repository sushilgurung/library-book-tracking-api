namespace Domain.Entities;

/// <summary>
/// Represents a book checkout transaction.
/// </summary>
public class Checkout : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the foreign key to the BookCopy.
    /// </summary>
    public int BookCopyId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the BookCopy.
    /// </summary>
    public BookCopy BookCopy { get; set; } = null!;

    /// <summary>
    /// Gets or sets the foreign key to the Member.
    /// </summary>
    public Guid MemberId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the Member.
    /// </summary>
    public Member Member { get; set; } = null!;

    /// <summary>
    /// Gets or sets the date and time when the book was checked out.
    /// </summary>
    public DateTime CheckoutDate { get; set; }

    /// <summary>
    /// Gets or sets the expected due date for the book return.
    /// </summary>
    public DateTime DueDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the book was returned (null if still checked out).
    /// </summary>
    public DateTime? ReturnDate { get; set; }

    /// <summary>
    /// Gets whether the book is currently checked out.
    /// </summary>
    public bool IsActive => ReturnDate == null;
}
