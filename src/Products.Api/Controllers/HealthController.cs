using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Constants;

namespace Products.Api.Controllers;

[AllowAnonymous]
[Route("health")]
public sealed class HealthController : ApiControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        status = ApiInfo.HealthStatusOk,
        service = ApiInfo.ServiceName,
        timestamp = DateTimeOffset.UtcNow
    });
}
