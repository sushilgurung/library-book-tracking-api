using Application.Features.Checkouts.Commands.CheckoutBook;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace IntegrationTests.Features.Checkouts;

public class CheckoutBookCommandTests : IntegrationTestBase
{
    [Fact]
    public async Task Handle_ValidCheckout_ShouldSucceed()
    {
        // Arrange
        var logger = Substitute.For<ILogger<CheckoutBookCommandHandler>>();
        var handler = new CheckoutBookCommandHandler(Context, logger);
        var command = new CheckoutBookCommand(
            ISBN: "978-0-13-468599-1",
            MemberId: Guid.Parse("a0000000-0000-0000-0000-000000000001")
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.CheckoutId.Should().BeGreaterThan(0);
        result.Message.Should().Contain("successfully");
        
        var checkout = await DbContext.Checkouts
            .FirstOrDefaultAsync(c => c.Id == result.Value.CheckoutId);
        checkout.Should().NotBeNull();
        checkout!.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_BookAlreadyCheckedOut_ShouldFail()
    {
        // Arrange
        var logger = Substitute.For<ILogger<CheckoutBookCommandHandler>>();
        var handler = new CheckoutBookCommandHandler(Context, logger);
        
        // First checkout - should succeed
        var firstCommand = new CheckoutBookCommand(
            ISBN: "978-0-13-468599-1",
            MemberId: Guid.Parse("a0000000-0000-0000-0000-000000000001")
        );
        var firstResult = await handler.Handle(firstCommand, CancellationToken.None);
        firstResult.IsSuccess.Should().BeTrue();

        // Second checkout by different member - should fail
        var secondCommand = new CheckoutBookCommand(
            ISBN: "978-0-13-468599-1",
            MemberId: Guid.Parse("a0000000-0000-0000-0000-000000000002")
        );

        // Act
        var result = await handler.Handle(secondCommand, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Book.AlreadyCheckedOut");
        result.Error.Description.Should().Contain("already checked out");
    }
}
