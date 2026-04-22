using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Products.Application.Abstractions;
using Products.Application.Constants;
using Products.Domain.Entities;
using Products.Infrastructure.Auth;
using Products.Infrastructure.Persistence;
using Products.Infrastructure.Persistence.Repositories;

namespace Products.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConfigKeys.DatabaseConnectionString)
            ?? throw new InvalidOperationException($"Connection string '{ConfigKeys.DatabaseConnectionString}' is missing.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(AuthConstants.JwtConfigSection))
            .ValidateDataAnnotations()
            .Validate(
                s => System.Text.Encoding.UTF8.GetByteCount(s.Key ?? string.Empty) >= AuthConstants.JwtMinKeyByteLength,
                $"JWT signing key must be at least {AuthConstants.JwtMinKeyByteLength} bytes.")
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IGenericRepository<Product, int>, GenericRepository<Product, int>>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
