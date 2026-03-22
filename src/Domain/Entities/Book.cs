namespace Domain.Entities;

/// <summary>
/// Represents a book in the library.
/// </summary>
public class Book : BaseEntity<int>
{
    /// <summary>
    /// Gets or sets the ISBN (International Standard Book Number) that uniquely identifies the book.
    /// </summary>
    public required string ISBN { get; set; }

    /// <summary>
    /// Gets or sets the title of the book.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Gets or sets the author of the book.
    /// </summary>
    public required string Author { get; set; }

    /// <summary>
    /// Gets or sets the publication year.
    /// </summary>
    public int? PublicationYear { get; set; }

    /// <summary>
    /// Navigation property for physical copies of this book metadata.
    /// </summary>
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}
