using Domain.Entities;
using FluentAssertions;

namespace UnitTests.Domain;

public class BookTests
{
    [Fact]
    public void Book_Creation_ShouldSetPropertiesCorrectly()
    {
        // Arrange & Act
        var book = new Book
        {
            ISBN = "978-0-13-468599-1",
            Title = "Clean Architecture",
            Author = "Robert C. Martin",
            PublicationYear = 2017,
            CreatedAt = DateTime.UtcNow
        };

        // Assert
        book.ISBN.Should().Be("978-0-13-468599-1");
        book.Title.Should().Be("Clean Architecture");
        book.Author.Should().Be("Robert C. Martin");
        book.PublicationYear.Should().Be(2017);
    }
}

public class CheckoutTests
{
    [Fact]
    public void Checkout_IsActive_ShouldReturnTrue_WhenReturnDateIsNull()
    {
        // Arrange
        var checkout = new Checkout
        {
            CheckoutDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14),
            ReturnDate = null,
            CreatedAt = DateTime.UtcNow
        };

        // Assert
        checkout.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Checkout_IsActive_ShouldReturnFalse_WhenReturnDateIsSet()
    {
        // Arrange
        var checkout = new Checkout
        {
            CheckoutDate = DateTime.UtcNow.AddDays(-14),
            DueDate = DateTime.UtcNow,
            ReturnDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow.AddDays(-14)
        };

        // Assert
        checkout.IsActive.Should().BeFalse();
    }
}
