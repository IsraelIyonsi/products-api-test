namespace Products.Application.Products.Dtos;

public sealed record ProductDto(
    int Id,
    string Name,
    string Colour,
    decimal Price,
    DateTimeOffset CreatedAt);
