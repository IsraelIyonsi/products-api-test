using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Products.Application.Auth.Dtos;
using Products.Application.Common;
using Products.IntegrationTests.Fixtures;
using Products.Infrastructure.Seeding;

namespace Products.IntegrationTests.Auth;

public sealed class AuthEndpointsTests : IClassFixture<ApiFactory>
{
    private const string LoginEndpoint = "/api/auth/login";
    private readonly ApiFactory _factory;

    public AuthEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_with_valid_credentials_returns_token()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(LoginEndpoint,
            new LoginRequest(DatabaseSeeder.DemoAdminUsername, DatabaseSeeder.DemoAdminPassword));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<BaseResponse<LoginResponse>>(JsonTestOptions.Default);
        body!.Success.Should().BeTrue();
        body.Data!.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(LoginEndpoint,
            new LoginRequest(DatabaseSeeder.DemoAdminUsername, "wrong-password"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_with_invalid_payload_returns_400()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(LoginEndpoint, new LoginRequest("", ""));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
