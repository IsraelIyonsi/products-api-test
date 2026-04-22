using FluentAssertions;
using Products.Application.Constants;
using Products.Application.Products.Dtos;
using Products.Application.Products.Validators;

namespace Products.UnitTests.Products;

public sealed class CreateProductValidatorTests
{
    private readonly CreateProductValidator _sut = new();

    [Fact]
    public void Valid_payload_passes()
    {
        var dto = new CreateProductDto("Lamp", "White", 49.99m);

        var result = _sut.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_fails(string name)
    {
        var dto = new CreateProductDto(name, "White", 10m);

        var result = _sut.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductDto.Name));
    }

    [Fact]
    public void Name_over_max_length_fails()
    {
        var longName = new string('x', ValidationRules.ProductNameMaxLength + 1);
        var dto = new CreateProductDto(longName, "White", 10m);

        var result = _sut.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_colour_fails(string colour)
    {
        var dto = new CreateProductDto("Lamp", colour, 10m);

        var result = _sut.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductDto.Colour));
    }

    [Fact]
    public void Negative_price_fails()
    {
        var dto = new CreateProductDto("Lamp", "White", -1m);

        var result = _sut.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductDto.Price));
    }

    [Fact]
    public void Price_over_max_fails()
    {
        var dto = new CreateProductDto("Lamp", "White", ValidationRules.ProductPriceMax + 1m);

        var result = _sut.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Boundary_prices_pass()
    {
        var min = new CreateProductDto("Lamp", "White", ValidationRules.ProductPriceMin);
        var max = new CreateProductDto("Lamp", "White", ValidationRules.ProductPriceMax);

        _sut.Validate(min).IsValid.Should().BeTrue();
        _sut.Validate(max).IsValid.Should().BeTrue();
    }
}
