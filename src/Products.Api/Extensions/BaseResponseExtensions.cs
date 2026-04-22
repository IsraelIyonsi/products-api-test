using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Common;

namespace Products.Api.Extensions;

public static class BaseResponseExtensions
{
    public static IActionResult ToActionResult<T>(this BaseResponse<T> response) =>
        response.Status switch
        {
            ResponseStatus.Success => new OkObjectResult(response),
            ResponseStatus.Created => new ObjectResult(response) { StatusCode = StatusCodes.Status201Created },
            ResponseStatus.ValidationError => new BadRequestObjectResult(response),
            ResponseStatus.NotFound => new NotFoundObjectResult(response),
            ResponseStatus.Unauthorized => new UnauthorizedObjectResult(response),
            ResponseStatus.Forbidden => new ObjectResult(response) { StatusCode = StatusCodes.Status403Forbidden },
            ResponseStatus.Conflict => new ConflictObjectResult(response),
            ResponseStatus.ServerError => new ObjectResult(response) { StatusCode = StatusCodes.Status500InternalServerError },
            _ => new ObjectResult(response) { StatusCode = StatusCodes.Status500InternalServerError }
        };
}
