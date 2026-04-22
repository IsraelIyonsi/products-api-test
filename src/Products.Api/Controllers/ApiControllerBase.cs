using Microsoft.AspNetCore.Mvc;
using Products.Api.Extensions;
using Products.Application.Common;

namespace Products.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Respond<T>(BaseResponse<T> response) => response.ToActionResult();
}
