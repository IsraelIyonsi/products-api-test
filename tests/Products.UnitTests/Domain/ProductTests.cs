using FluentAssertions;
using Products.Domain.Entities;

namespace Products.UnitTests.Domain;

public sealed class ProductTests
{
    [Fact]
    public void Constructor_sets_properties()
    {
        var product = new Product("Lamp", "White", 49.99m);

        product.Name.Should().Be("Lamp");
        product.Colour.Should().Be("White");
        product.Price.Should().Be(49.99m);
        product.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Constructor_trims_whitespace()
    {
        var product = new Product("  Lamp  ", "  White  ", 10m);

        product.Name.Should().Be("Lamp");
        product.Colour.Should().Be("White");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_rejects_blank_name(string? name)
    {
        Action act = () => new Product(name!, "White", 10m);

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_rejects_blank_colour(string? colour)
    {
        Action act = () => new Product("Lamp", colour!, 10m);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_rejects_negative_price()
    {
        Action act = () => new Product("Lamp", "White", -0.01m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void ChangePrice_rejects_negative_value()
    {
        var product = new Product("Lamp", "White", 10m);

        Action act = () => product.ChangePrice(-1m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
