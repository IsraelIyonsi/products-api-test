using System.Net.Http.Json;
using FluentAssertions;
using Products.Application.Auth.Dtos;
using Products.Application.Common;
using Products.Infrastructure.Seeding;

namespace Products.IntegrationTests.Fixtures;

public static class AuthHelper
{
    private const string LoginEndpoint = "/api/auth/login";

    public static Task<string> LoginAsAdminAsync(HttpClient client) =>
        LoginAsync(client, DatabaseSeeder.DemoAdminUsername, DatabaseSeeder.DemoAdminPassword);

    public static Task<string> LoginAsReaderAsync(HttpClient client) =>
        LoginAsync(client, DatabaseSeeder.DemoReaderUsername, DatabaseSeeder.DemoReaderPassword);

    private static async Task<string> LoginAsync(HttpClient client, string username, string password)
    {
        var response = await client.PostAsJsonAsync(LoginEndpoint, new LoginRequest(username, password));
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<BaseResponse<LoginResponse>>(JsonTestOptions.Default);
        payload.Should().NotBeNull();
        payload!.Success.Should().BeTrue();
        payload.Data.Should().NotBeNull();

        return payload.Data!.AccessToken;
    }
}
