using FluentValidation;
using Products.Application.Abstractions;
using Products.Application.Common;
using Products.Application.Constants;
using Products.Application.Products.Dtos;
using Products.Domain.Entities;

namespace Products.Application.Products.Services;

public sealed class ProductService : IProductService
{
    private static readonly Func<Product, ProductDto> ToDto = ProductProjections.ToDto.Compile();

    private readonly IGenericRepository<Product, int> _products;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<ProductQuery> _queryValidator;

    public ProductService(
        IGenericRepository<Product, int> products,
        IValidator<CreateProductDto> createValidator,
        IValidator<ProductQuery> queryValidator)
    {
        _products = products;
        _createValidator = createValidator;
        _queryValidator = queryValidator;
    }

    public async Task<BaseResponse<ProductDto>> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BaseResponse<ProductDto>.ValidationFailure(validation);
        }

        var product = new Product(dto.Name, dto.Colour, dto.Price);
        var persisted = await _products.AddAsync(product, cancellationToken);

        return BaseResponse<ProductDto>.Created(ToDto(persisted), Messages.ProductCreated);
    }

    public async Task<BaseResponse<IReadOnlyList<ProductDto>>> GetAllAsync(ProductQuery query, CancellationToken cancellationToken = default)
    {
        var validation = await _queryValidator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
        {
            return BaseResponse<IReadOnlyList<ProductDto>>.ValidationFailure(validation);
        }

        var items = string.IsNullOrWhiteSpace(query.Colour)
            ? await _products.QueryAsync(null, ProductProjections.ToDto, cancellationToken)
            : await _products.QueryAsync(p => p.Colour == query.Colour, ProductProjections.ToDto, cancellationToken);

        return BaseResponse<IReadOnlyList<ProductDto>>.Ok(items, Messages.ProductsRetrieved);
    }
}
