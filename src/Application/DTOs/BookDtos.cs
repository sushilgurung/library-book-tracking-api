namespace Application.DTOs;

/// <summary>
/// DTO for book information with checkout status.
/// </summary>
public class BookDto
{
    public int Id { get; set; }
    public required string ISBN { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public int? PublicationYear { get; set; }
    public bool IsAvailable { get; set; }
    public int AvailableBooks { get; set; }
}

/// <summary>
/// DTO for member's checked out books.
/// </summary>
public class MemberCheckedOutBooksDto
{
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public List<CheckedOutBookDto> CheckedOutBooks { get; set; } = new();
}

/// <summary>
/// DTO for a checked out book.
/// </summary>
public class CheckedOutBookDto
{
    public int CheckoutId { get; set; }
    public int BookId { get; set; }
    public required string ISBN { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public DateTime CheckoutDate { get; set; }
    public DateTime DueDate { get; set; }
}

/// <summary>
/// DTO for member list items.
/// </summary>
public class MemberListDto
{
    public Guid MemberId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
}
