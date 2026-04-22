using Microsoft.EntityFrameworkCore;
using Products.Application.Abstractions;
using Products.Domain.Entities;
using Products.Domain.Enums;
using Products.Infrastructure.Persistence;

namespace Products.Infrastructure.Seeding;

public static class DatabaseSeeder
{
    public const string DemoAdminUsername = "admin";
    public const string DemoAdminPassword = "Admin#123";
    public const string DemoReaderUsername = "reader";
    public const string DemoReaderPassword = "Reader#123";

    private static readonly SemaphoreSlim SeedLock = new(1, 1);

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher hasher, CancellationToken cancellationToken = default)
    {
        await SeedLock.WaitAsync(cancellationToken);
        try
        {
            await context.Database.MigrateAsync(cancellationToken);

            await SeedUserIfMissingAsync(context, hasher, DemoAdminUsername, DemoAdminPassword, UserRole.Admin, cancellationToken);
            await SeedUserIfMissingAsync(context, hasher, DemoReaderUsername, DemoReaderPassword, UserRole.Reader, cancellationToken);

            if (!await context.Products.AnyAsync(cancellationToken))
            {
                context.Products.AddRange(
                    new Product("Aurora Desk Lamp", "White", 49.99m),
                    new Product("Helios Chair", "Black", 229.00m),
                    new Product("Meridian Rug", "Red", 189.50m),
                    new Product("Nova Wall Clock", "White", 34.75m),
                    new Product("Orion Bookshelf", "Oak", 359.00m));
                await context.SaveChangesAsync(cancellationToken);
            }
        }
        finally
        {
            SeedLock.Release();
        }
    }

    private static async Task SeedUserIfMissingAsync(
        AppDbContext context,
        IPasswordHasher hasher,
        string username,
        string password,
        UserRole role,
        CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(u => u.Username == username, cancellationToken))
        {
            return;
        }

        try
        {
            context.Users.Add(new User(username, hasher.Hash(password), role));
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            if (!await context.Users.AnyAsync(u => u.Username == username, cancellationToken))
            {
                throw;
            }
        }
    }
}
