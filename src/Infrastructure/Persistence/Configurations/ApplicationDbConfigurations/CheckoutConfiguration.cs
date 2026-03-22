using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.ApplicationDbConfigurations;

/// <summary>
/// Entity configuration for <see cref="Checkout"/>.
/// </summary>
internal sealed class CheckoutConfiguration : IEntityTypeConfiguration<Checkout>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Checkout> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasIndex(e => new { e.BookCopyId, e.ReturnDate });

        builder.Property(e => e.BookCopyId)
            .IsRequired();

        builder.Property(e => e.MemberId)
            .IsRequired();

        builder.Property(e => e.CheckoutDate)
            .IsRequired();

        builder.Property(e => e.DueDate)
            .IsRequired();

        builder.Property(e => e.ReturnDate)
            .IsRequired(false);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);

        builder.HasOne(e => e.BookCopy)
            .WithMany(bc => bc.Checkouts)
            .HasForeignKey(e => e.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Member)
            .WithMany(m => m.Checkouts)
            .HasForeignKey(e => e.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
