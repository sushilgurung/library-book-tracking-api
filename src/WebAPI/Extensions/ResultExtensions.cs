using Application.Common.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Extensions;

/// <summary>
/// Extension methods for converting Result objects to HTTP responses.
/// </summary>
public static class ResultExtensions
{

    /// <summary>
    /// Converts a Result with value to an IActionResult based on success/failure and error type.
    /// </summary>
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            if (string.IsNullOrEmpty(result.Message))
            {
                return new OkObjectResult(result.Value);
            }
            
            return new OkObjectResult(new 
            { 
                data = result.Value, 
                message = result.Message 
            });
        }

        if (result.Error is ValidationError validationError)
        {
            var errors = validationError.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.Description).ToArray());

            return new BadRequestObjectResult(new
            {
                success = false,
                title = "One or more validation errors occurred.",
                status = StatusCodes.Status400BadRequest,
                errors
            });
        }

        return result.Error.Type switch
        {
            ErrorType.NotFound => new NotFoundObjectResult(new 
            { 
                error = result.Error.Code,
                message = result.Error.Description 
            }),
            ErrorType.Validation => new BadRequestObjectResult(new 
            { 
                error = result.Error.Code,
                message = result.Error.Description 
            }),
            ErrorType.Conflict => new ConflictObjectResult(new 
            { 
                error = result.Error.Code,
                message = result.Error.Description 
            }),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(new 
            { 
                error = result.Error.Code,
                message = result.Error.Description 
            }),
            ErrorType.Forbidden => new ObjectResult(new 
            { 
                error = result.Error.Code,
                message = result.Error.Description 
            }) 
                { StatusCode = StatusCodes.Status403Forbidden },
            _ => new ObjectResult(new 
            { 
                error = result.Error.Code,
                message = result.Error.Description 
            }) 
                { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }
}
