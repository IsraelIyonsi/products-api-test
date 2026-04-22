using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Products.Application.Constants;
using Products.Infrastructure.Auth;

namespace Products.IntegrationTests.Fixtures;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string ConnectionStringsSection = "ConnectionStrings";
    private const string JwtKey = "integration-tests-signing-key-must-be-32b+";
    private const string JwtIssuer = "integration-tests";
    private const string JwtAudience = "integration-tests-clients";
    private const int JwtAccessTokenMinutes = 30;

    public readonly string DbPath = Path.Combine(
        Path.GetTempPath(),
        $"products-api-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{ConnectionStringsSection}:{ConfigKeys.DatabaseConnectionString}"] = $"Data Source={DbPath}",
                [$"{AuthConstants.JwtConfigSection}:{nameof(JwtSettings.Key)}"] = JwtKey,
                [$"{AuthConstants.JwtConfigSection}:{nameof(JwtSettings.Issuer)}"] = JwtIssuer,
                [$"{AuthConstants.JwtConfigSection}:{nameof(JwtSettings.Audience)}"] = JwtAudience,
                [$"{AuthConstants.JwtConfigSection}:{nameof(JwtSettings.AccessTokenMinutes)}"] = JwtAccessTokenMinutes.ToString()
            });
        });
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        SqliteConnection.ClearAllPools();

        if (File.Exists(DbPath))
        {
            try { File.Delete(DbPath); } catch { }
        }
    }
}
