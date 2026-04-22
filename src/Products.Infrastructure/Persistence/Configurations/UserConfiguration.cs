using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.Application.Constants;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(ValidationRules.UsernameMaxLength)
            .UseCollation(DbCollations.CaseInsensitive);

        builder.HasIndex(u => u.Username).IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(ValidationRules.PasswordHashMaxLength);

        builder.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(ValidationRules.UserRoleNameMaxLength)
            .IsRequired();
    }
}
