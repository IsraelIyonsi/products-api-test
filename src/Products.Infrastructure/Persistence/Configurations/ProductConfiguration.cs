using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.Application.Constants;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(ValidationRules.ProductNameMaxLength);

        builder.Property(p => p.Colour)
            .IsRequired()
            .HasMaxLength(ValidationRules.ProductColourMaxLength)
            .UseCollation(DbCollations.CaseInsensitive);

        builder.Property(p => p.Price)
            .HasPrecision(ValidationRules.ProductPricePrecision, ValidationRules.ProductPriceScale);

        builder.Property(p => p.CreatedAt).IsRequired();

        builder.HasIndex(p => p.Colour);
    }
}
