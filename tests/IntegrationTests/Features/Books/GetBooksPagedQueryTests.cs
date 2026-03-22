using Application.Features.Books.Queries.GetBooksPaged;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace IntegrationTests.Features.Books;

public class GetBooksPagedQueryTests : IntegrationTestBase
{
    [Fact]
    public async Task Handle_WithDefaultPagination_ReturnsFirstPageOfBooks()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            PageNumber = 1,
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().HaveCount(2); // Total books in seed data
        pagedResult.PageNumber.Should().Be(1);
        pagedResult.PageSize.Should().Be(10);
        pagedResult.TotalCount.Should().Be(2);
        pagedResult.TotalPages.Should().Be(1);
        pagedResult.HasNextPage.Should().BeFalse();
        pagedResult.HasPreviousPage.Should().BeFalse();
        pagedResult.Items.Should().OnlyContain(book => book.AvailableBooks == 1);
    }

    [Fact]
    public async Task Handle_WithSecondPage_ReturnsEmptyWhenBeyondData()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            PageNumber = 2,
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().BeEmpty(); // No more books on page 2
        pagedResult.PageNumber.Should().Be(2);
        pagedResult.PageSize.Should().Be(10);
        pagedResult.TotalCount.Should().Be(2);
        pagedResult.TotalPages.Should().Be(1);
        pagedResult.HasNextPage.Should().BeFalse();
        pagedResult.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithISBNFilter_ReturnsFilteredBooks()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            ISBN = "978-0-13-468599", // Should match Clean Architecture
            PageNumber = 1,
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().HaveCount(1);
        pagedResult.Items.First().ISBN.Should().Contain("978-0-13-468599");
        pagedResult.Items.First().Title.Should().Be("Clean Architecture");
    }

    [Fact]
    public async Task Handle_WithTitleFilter_ReturnsFilteredBooks()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            Title = "Clean Code",
            PageNumber = 1,
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().HaveCount(1);
        pagedResult.Items.First().Title.Should().Contain("Clean Code");
    }

    [Fact]
    public async Task Handle_WithBothFilters_ReturnsBooksMatchingBothFilters()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            ISBN = "978-0",
            Title = "Clean",
            PageNumber = 1,
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().HaveCount(2); // Both books match "978-0" and contain "Clean"
        pagedResult.Items.Should().OnlyContain(b => b.ISBN.Contains("978-0") && b.Title.Contains("Clean"));
    }

    [Fact]
    public async Task Handle_WithNoMatchingFilters_ReturnsEmptyResult()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            ISBN = "999-9-9999-9999-9", // Non-existent ISBN
            PageNumber = 1,
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().BeEmpty();
        pagedResult.TotalCount.Should().Be(0);
        pagedResult.TotalPages.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WithInvalidPageNumber_UsesValidatedValue()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            PageNumber = -1, // Invalid
            PageSize = 10
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.PageNumber.Should().Be(1); // Should default to 1
        pagedResult.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_WithInvalidPageSize_UsesValidatedValue()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            PageNumber = 1,
            PageSize = 200 // Exceeds max of 100
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.PageSize.Should().Be(100); // Should cap at 100
    }

    [Fact]
    public async Task Handle_WithSmallPageSize_ReturnsPartialResults()
    {
        // Arrange
        var query = new GetBooksPagedQuery
        {
            PageNumber = 1,
            PageSize = 1 // Get only 1 book per page
        };

        var logger = Substitute.For<ILogger<GetBooksPagedQueryHandler>>();
        var handler = new GetBooksPagedQueryHandler(Context, logger);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var pagedResult = result.Value;
        pagedResult.Items.Should().HaveCount(1);
        pagedResult.TotalCount.Should().Be(2);
        pagedResult.TotalPages.Should().Be(2);
        pagedResult.HasNextPage.Should().BeTrue();
        pagedResult.HasPreviousPage.Should().BeFalse();
    }
}
