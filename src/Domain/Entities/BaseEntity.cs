namespace Domain.Entities;

/// <summary>
/// Base entity class with common properties for all domain entities.
/// </summary>
public abstract class BaseEntity<TKey>
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public TKey Id { get; set; } = default!;

    /// <summary>
    /// Gets or sets the date and time when the entity was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the entity was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
