using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.ApplicationDbConfigurations;

/// <summary>
/// Entity configuration for <see cref="BookCopy"/>.
/// </summary>
internal sealed class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasIndex(e => new { e.BookId, e.CopyNumber })
            .IsUnique();

        builder.Property(e => e.BookId)
            .IsRequired();

        builder.Property(e => e.CopyNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
    }
}
