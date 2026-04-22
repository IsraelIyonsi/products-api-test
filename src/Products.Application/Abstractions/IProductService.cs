using Products.Application.Common;
using Products.Application.Products.Dtos;

namespace Products.Application.Abstractions;

public interface IProductService
{
    Task<BaseResponse<ProductDto>> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<BaseResponse<IReadOnlyList<ProductDto>>> GetAllAsync(ProductQuery query, CancellationToken cancellationToken = default);
}
