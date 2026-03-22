using Application.Features.Books.Queries.GetBooksPaged;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

/// <summary>
/// Represents an API controller that provides endpoints for retrieving books with support for pagination and filtering.
/// </summary>
/// <remarks>This controller handles HTTP requests related to book retrieval operations. All responses are
/// returned in JSON format. Inherits from BaseApiController, which may provide shared functionality for API controllers
/// in the application.</remarks>
[Produces("application/json")]
public class BooksController : BaseApiController
{

    /// <summary>
    /// Gets books with pagination and optional filtering.
    /// </summary>
    /// <param name="query">The paged query with optional ISBN and Title filters.</param>
    /// <returns>A paginated list of books with their availability status.</returns>
    /// <response code="200">Returns the paginated list of books</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBooksPaged([FromQuery] GetBooksPagedQuery query)
    {
        Logger.LogInformation("Getting paged books with PageNumber: {PageNumber}, PageSize: {PageSize}, ISBN: {ISBN}, Title: {Title}",
            query.PageNumber, query.PageSize, query.ISBN ?? "null", query.Title ?? "null");
        
        var result = await Mediator.Send(query);
        
        Logger.LogInformation("Retrieved {Count} books, IsSuccess: {IsSuccess}",
            result.IsSuccess ? result.Value.Items.Count : 0, result.IsSuccess);
        
        return result.ToActionResult();
    }
}
