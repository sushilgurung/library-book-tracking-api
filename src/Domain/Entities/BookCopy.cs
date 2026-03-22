namespace Domain.Entities;

/// <summary>
/// Represents a physical copy of a book metadata record.
/// </summary>
public class BookCopy : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the foreign key to the book metadata.
    /// </summary>
    public int BookId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the book metadata.
    /// </summary>
    public Book Book { get; set; } = null!;

    /// <summary>
    /// Gets or sets a unique copy number within a book title.
    /// </summary>
    public required string CopyNumber { get; set; }

    /// <summary>
    /// Navigation property for checkouts of this physical copy.
    /// </summary>
    public ICollection<Checkout> Checkouts { get; set; } = new List<Checkout>();
}
