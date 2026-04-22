using FluentAssertions;
using FluentValidation;
using Moq;
using Products.Application.Abstractions;
using Products.Application.Common;
using Products.Application.Constants;
using Products.Application.Products.Dtos;
using Products.Application.Products.Services;
using Products.Application.Products.Validators;
using Products.Domain.Entities;

namespace Products.UnitTests.Products;

public sealed class ProductServiceTests
{
    private readonly Mock<IGenericRepository<Product, int>> _repository = new();
    private readonly IValidator<CreateProductDto> _createValidator = new CreateProductValidator();
    private readonly IValidator<ProductQuery> _queryValidator = new ProductQueryValidator();

    private ProductService CreateSut() =>
        new(_repository.Object, _createValidator, _queryValidator);

    [Fact]
    public async Task CreateAsync_with_valid_payload_returns_created()
    {
        var dto = new CreateProductDto("Lamp", "White", 49.99m);
        _repository
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        var response = await CreateSut().CreateAsync(dto);

        response.Success.Should().BeTrue();
        response.Status.Should().Be(ResponseStatus.Created);
        response.Data.Should().NotBeNull();
        response.Data!.Name.Should().Be("Lamp");
        response.Data.Colour.Should().Be("White");
        response.Data.Price.Should().Be(49.99m);
    }

    [Fact]
    public async Task CreateAsync_with_invalid_payload_returns_validation_error()
    {
        var dto = new CreateProductDto("", "", -5m);

        var response = await CreateSut().CreateAsync(dto);

        response.Success.Should().BeFalse();
        response.Status.Should().Be(ResponseStatus.ValidationError);
        response.Errors.Should().NotBeEmpty();
        _repository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_without_colour_returns_all_products()
    {
        var items = new List<ProductDto>
        {
            new(1, "A", "Red", 10m, DateTimeOffset.UtcNow),
            new(2, "B", "Blue", 20m, DateTimeOffset.UtcNow)
        };
        _repository
            .Setup(r => r.QueryAsync(
                null,
                It.IsAny<System.Linq.Expressions.Expression<Func<Product, ProductDto>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

        var response = await CreateSut().GetAllAsync(new ProductQuery());

        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_with_colour_filters_results()
    {
        var filtered = new List<ProductDto>
        {
            new(1, "A", "Red", 10m, DateTimeOffset.UtcNow)
        };
        _repository
            .Setup(r => r.QueryAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<Product, ProductDto>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(filtered);

        var response = await CreateSut().GetAllAsync(new ProductQuery("Red"));

        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(1);
        response.Data![0].Colour.Should().Be("Red");
    }

    [Fact]
    public async Task GetAllAsync_with_invalid_colour_length_returns_validation_error()
    {
        var longColour = new string('x', ValidationRules.ProductColourMaxLength + 1);

        var response = await CreateSut().GetAllAsync(new ProductQuery(longColour));

        response.Status.Should().Be(ResponseStatus.ValidationError);
    }
}
