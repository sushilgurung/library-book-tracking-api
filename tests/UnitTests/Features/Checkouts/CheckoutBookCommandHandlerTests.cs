using Application;
using Application.Features.Checkouts.Commands.CheckoutBook;
using Domain.Entities;
using FluentAssertions;
using FluentValidation.TestHelper;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using UnitTests.Helpers;

namespace UnitTests.Features.Checkouts;

/// <summary>
/// Unit tests for CheckoutBookCommand validation and structure.
/// Note: Handler logic is tested in IntegrationTests with real database context.
/// Mocking EF Core async queries in unit tests requires complex setup and is better tested via integration tests.
/// </summary>
public class CheckoutBookCommandHandlerTests
{
    [Fact]
    public void CheckoutBookCommand_ShouldHaveRequiredProperties()
    {
        // Arrange
        var isbn = "978-0-13-468599-1";
        var memberId = Guid.NewGuid();

        // Act
        var command = new CheckoutBookCommand(isbn, memberId);

        // Assert
        command.ISBN.Should().Be(isbn);
        command.MemberId.Should().Be(memberId);
    }

    [Fact]
    public void CheckoutBookResponse_ShouldHaveCorrectStructure()
    {
        // Arrange & Act
        var response = new CheckoutBookResponse
        {
            CheckoutId = 1,
            ISBN = "978-0-13-468599-1",
            MemberId = Guid.NewGuid(),
            CheckoutDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14)
        };

        // Assert
        response.CheckoutId.Should().Be(1);
        response.ISBN.Should().Be("978-0-13-468599-1");
        response.CheckoutDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("1234567890")] // Valid 10-digit ISBN
    [InlineData("1234567890123")] // Valid 13-digit ISBN
    [InlineData("123-456-789-0")] // Valid 10-digit ISBN with hyphens
    [InlineData("978-0-13-468599-1")] // Valid 13-digit ISBN with hyphens
    [InlineData("123 456 789 0")] // Valid 10-digit ISBN with spaces
    public async Task Validator_ShouldNotRejectValidISBNFormat(string isbn)
    {
        // Arrange
        var context = CreateMockContext(bookExists: true, memberExists: true, matchingISBN: isbn);
        var validator = new CheckoutBookCommandValidator(context);
        var command = new CheckoutBookCommand(isbn, Guid.NewGuid());

        // Act
        var result = await validator.TestValidateAsync(command);

        // Assert - Should not have format validation error
        // May have "not found" error since mock has fixed ISBN, but format should be valid
        result.Errors.Should().NotContain(e => e.ErrorMessage.Contains("must be a valid format"));
    }

    [Theory]
    [InlineData("")] // Empty ISBN
    [InlineData(" ")] // Whitespace ISBN
    [InlineData("123")] // Too short
    [InlineData("12345678901234")] // Too long (14 digits)
    [InlineData("ABC1234567")] // Contains letters
    [InlineData("123-456")] // Too short even with hyphens
    public async Task Validator_ShouldRejectInvalidISBNFormat(string isbn)
    {
        // Arrange
        var context = CreateMockContext(bookExists: false, memberExists: true);
        var validator = new CheckoutBookCommandValidator(context);
        var command = new CheckoutBookCommand(isbn, Guid.NewGuid());

        // Act
        var result = await validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ISBN);
    }

    [Fact]
    public async Task Validator_ShouldRejectEmptyMemberId()
    {
        // Arrange
        var context = CreateMockContext(bookExists: true, memberExists: false);
        var validator = new CheckoutBookCommandValidator(context);
        var command = new CheckoutBookCommand("1234567890", Guid.Empty);

        // Act
        var result = await validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.MemberId);
    }

    [Fact]
    public async Task Validator_ShouldRejectNonExistentBook()
    {
        // Arrange
        var context = CreateMockContext(bookExists: false, memberExists: true, matchingISBN: null);
        var validator = new CheckoutBookCommandValidator(context);
        var command = new CheckoutBookCommand("1234567890", Guid.NewGuid());

        // Act
        var result = await validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ISBN)
            .WithErrorMessage("Book with ISBN '1234567890' not found.");
    }

    [Fact]
    public async Task Validator_ShouldRejectNonExistentMember()
    {
        // Arrange
        var testISBN = "1234567890";
        var memberId = Guid.NewGuid();
        var context = CreateMockContext(bookExists: true, memberExists: false, matchingISBN: testISBN);
        var validator = new CheckoutBookCommandValidator(context);
        var command = new CheckoutBookCommand(testISBN, memberId);

        // Act
        var result = await validator.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.MemberId)
            .WithErrorMessage($"Member with ID '{memberId}' not found.");
    }

    [Fact]
    public async Task Validator_ShouldAcceptValidCommand()
    {
        // Arrange
        var testISBN = "978-0-13-468599-1";
        var testMemberId = Guid.NewGuid();
        var context = CreateMockContext(bookExists: true, memberExists: true, matchingISBN: testISBN, matchingMemberId: testMemberId);
        var validator = new CheckoutBookCommandValidator(context);
        var command = new CheckoutBookCommand(testISBN, testMemberId);

        // Act
        var result = await validator.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    private IApplicationDbContext CreateMockContext(bool bookExists, bool memberExists, string? matchingISBN = null, Guid? matchingMemberId = null)
    {
        var context = Substitute.For<IApplicationDbContext>();
        
        // Mock Books DbSet
        var books = new List<Book>().AsQueryable();
        if (bookExists)
        {
            books = new List<Book> { new Book { ISBN = matchingISBN ?? "any-isbn", Title = "Test Book", Author = "Test Author" } }.AsQueryable();
        }
        var mockBookSet = Substitute.For<DbSet<Book>, IQueryable<Book>>();
        ((IQueryable<Book>)mockBookSet).Provider.Returns(new TestAsyncQueryProvider<Book>(books.Provider));
        ((IQueryable<Book>)mockBookSet).Expression.Returns(books.Expression);
        ((IQueryable<Book>)mockBookSet).ElementType.Returns(books.ElementType);
        ((IQueryable<Book>)mockBookSet).GetEnumerator().Returns(books.GetEnumerator());
        context.Books.Returns(mockBookSet);

        // Mock Members DbSet
        var members = new List<Member>().AsQueryable();
        if (memberExists)
        {
            members = new List<Member> { new Member { Id = matchingMemberId ?? Guid.NewGuid(), FirstName = "John", LastName = "Doe", Email = "john@example.com" } }.AsQueryable();
        }
        var mockMemberSet = Substitute.For<DbSet<Member>, IQueryable<Member>>();
        ((IQueryable<Member>)mockMemberSet).Provider.Returns(new TestAsyncQueryProvider<Member>(members.Provider));
        ((IQueryable<Member>)mockMemberSet).Expression.Returns(members.Expression);
        ((IQueryable<Member>)mockMemberSet).ElementType.Returns(members.ElementType);
        ((IQueryable<Member>)mockMemberSet).GetEnumerator().Returns(members.GetEnumerator());
        context.Members.Returns(mockMemberSet);

        return context;
    }
}
