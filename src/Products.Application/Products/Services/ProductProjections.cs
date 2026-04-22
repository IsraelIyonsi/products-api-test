using System.Linq.Expressions;
using Products.Application.Products.Dtos;
using Products.Domain.Entities;

namespace Products.Application.Products.Services;

public static class ProductProjections
{
    public static readonly Expression<Func<Product, ProductDto>> ToDto =
        p => new ProductDto(p.Id, p.Name, p.Colour, p.Price, p.CreatedAt);
}
