using Application.Features.Members.Queries.GetMemberCheckedOutBooks;
using Application.Features.Members.Queries.GetMembersPaged;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

/// <summary>
/// Represents an API controller for managing library members and their related operations.
/// </summary>
/// <remarks>This controller provides endpoints for retrieving information about members, such as the books
/// currently checked out by a specific member. All responses are returned in JSON format. Inherits from
/// BaseApiController, which may provide shared functionality for API controllers in the application.</remarks>
[Produces("application/json")]
public class MembersController : BaseApiController
{
    /// <summary>
    /// Gets members with pagination and optional filtering by member ID, first name, last name, and email.
    /// </summary>
    /// <param name="query">The paged query with optional member filters.</param>
    /// <returns>A paginated list of members.</returns>
    /// <response code="200">Returns the paginated list of members</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMembersPaged([FromQuery] GetMembersPagedQuery query)
    {
        Logger.LogInformation(
            "Getting paged members with PageNumber: {PageNumber}, PageSize: {PageSize}, MemberId: {MemberId}, FirstName: {FirstName}, LastName: {LastName}, Email: {Email}",
            query.PageNumber,
            query.PageSize,
            query.MemberId,
            query.FirstName ?? "null",
            query.LastName ?? "null",
            query.Email ?? "null");

        var result = await Mediator.Send(query);

        Logger.LogInformation("Retrieved {Count} members, IsSuccess: {IsSuccess}",
            result.IsSuccess ? result.Value.Items.Count : 0,
            result.IsSuccess);

        return result.ToActionResult();
    }

    /// <summary>
    /// Gets all books currently checked out by a specific member.
    /// </summary>
    /// <param name="memberId">The unique GUID identifier of the member</param>
    /// <returns>A list of books currently checked out by the member</returns>
    /// <response code="200">Returns the member's checked out books</response>
    /// <response code="404">If the member is not found</response>
    [HttpGet("{memberId:guid}/checked-out-books")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMemberCheckedOutBooks(Guid memberId)
    {
        Logger.LogInformation("Getting checked out books for MemberId: {MemberId}", memberId);
        
        var result = await Mediator.Send(new GetMemberCheckedOutBooksQuery(memberId));
        
        Logger.LogInformation("Retrieved checked out books for MemberId: {MemberId}, Count: {Count}, IsSuccess: {IsSuccess}",
            memberId, result.IsSuccess ? result.Value.CheckedOutBooks.Count : 0, result.IsSuccess);
        
        return result.ToActionResult();
    }
}
