using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Abstractions;
using Products.Application.Constants;
using Products.Application.Products.Dtos;

namespace Products.Api.Controllers;

[Authorize]
[Route("api/products")]
public sealed class ProductsController : ApiControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [Authorize(Policy = AuthConstants.Policies.CanReadProducts)]
    public async Task<IActionResult> GetAll([FromQuery] string? colour, CancellationToken cancellationToken) =>
        Respond(await _productService.GetAllAsync(new ProductQuery(colour), cancellationToken));

    [HttpPost]
    [Authorize(Policy = AuthConstants.Policies.CanCreateProducts)]
    public async Task<IActionResult> Create(CreateProductDto dto, CancellationToken cancellationToken) =>
        Respond(await _productService.CreateAsync(dto, cancellationToken));
}
