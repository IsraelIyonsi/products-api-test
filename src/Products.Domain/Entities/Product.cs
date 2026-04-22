namespace Products.Domain.Entities;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Colour { get; private set; } = default!;
    public decimal Price { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Product() { }

    public Product(string name, string colour, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(colour)) throw new ArgumentException("Product colour is required.", nameof(colour));
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "Product price cannot be negative.");

        Name = name.Trim();
        Colour = colour.Trim();
        Price = price;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name is required.", nameof(name));
        Name = name.Trim();
    }

    public void Recolour(string colour)
    {
        if (string.IsNullOrWhiteSpace(colour)) throw new ArgumentException("Product colour is required.", nameof(colour));
        Colour = colour.Trim();
    }

    public void ChangePrice(decimal price)
    {
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "Product price cannot be negative.");
        Price = price;
    }
}
