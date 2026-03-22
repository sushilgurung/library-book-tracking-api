namespace Domain.Entities;

/// <summary>
/// Represents a library member.
/// </summary>
public class Member : BaseEntity<Guid>
{

    /// <summary>
    /// Gets or sets the first name of the member.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name of the member.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Gets or sets the email address of the member.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the member.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the date when the member joined.
    /// </summary>
    public DateTime MembershipDate { get; set; }

    /// <summary>
    /// Navigation property for checkouts by this member.
    /// </summary>
    public ICollection<Checkout> Checkouts { get; set; } = new List<Checkout>();
}
