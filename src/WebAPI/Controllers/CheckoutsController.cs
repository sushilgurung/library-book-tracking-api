using Application.Features.Checkouts.Commands.CheckoutBook;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

/// <summary>
/// Controller for managing book checkouts.
/// </summary>
[Produces("application/json")]
public class CheckoutsController : BaseApiController
{

    /// <summary>
    /// Checks out a book for a member.
    /// </summary>
    /// <param name="command">The checkout command containing ISBN and member ID.</param>
    /// <returns>Result of the checkout operation</returns>
    /// <response code="200">Book checked out successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If book or member not found</response>
    /// <response code="409">If book is already checked out</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CheckoutBook([FromBody] CheckoutBookCommand command)
    {
        Logger.LogInformation("Checkout book request received for ISBN: {ISBN}, MemberId: {MemberId}",
            command.ISBN, command.MemberId);

        var result = await Mediator.Send(command);

        Logger.LogInformation("Checkout book result for ISBN: {ISBN}, MemberId: {MemberId}, IsSuccess: {IsSuccess}",
            command.ISBN, command.MemberId, result.IsSuccess);

        return result.ToActionResult();
    }
}
