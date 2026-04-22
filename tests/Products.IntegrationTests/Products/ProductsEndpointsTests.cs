using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Products.Application.Common;
using Products.Application.Products.Dtos;
using Products.IntegrationTests.Fixtures;

namespace Products.IntegrationTests.Products;

public sealed class ProductsEndpointsTests : IClassFixture<ApiFactory>
{
    private const string ProductsEndpoint = "/api/products";
    private const string BearerScheme = "Bearer";
    private readonly ApiFactory _factory;

    public ProductsEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_without_token_returns_401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(ProductsEndpoint);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Post_without_token_returns_401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ProductsEndpoint,
            new CreateProductDto("Test", "Red", 10m));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Post_as_reader_returns_403()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsReaderAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.PostAsJsonAsync(
            ProductsEndpoint,
            new CreateProductDto("Test", "Red", 10m));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Post_as_admin_creates_product()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.PostAsJsonAsync(
            ProductsEndpoint,
            new CreateProductDto("Spectra Vase", "Teal", 24.50m));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<BaseResponse<ProductDto>>(JsonTestOptions.Default);
        body!.Success.Should().BeTrue();
        body.Data!.Name.Should().Be("Spectra Vase");
        body.Data.Colour.Should().Be("Teal");
        body.Data.Price.Should().Be(24.50m);
        body.Data.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Post_with_invalid_payload_returns_400()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.PostAsJsonAsync(
            ProductsEndpoint,
            new CreateProductDto("", "", -1m));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_as_reader_returns_all_seeded_products()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsReaderAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.GetAsync(ProductsEndpoint);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<BaseResponse<IReadOnlyList<ProductDto>>>(JsonTestOptions.Default);
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Get_by_colour_returns_filtered_products()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.GetAsync($"{ProductsEndpoint}?colour=White");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<BaseResponse<IReadOnlyList<ProductDto>>>(JsonTestOptions.Default);
        body!.Data.Should().OnlyContain(p => p.Colour.Equals("White", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Get_by_colour_is_case_insensitive()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.GetAsync($"{ProductsEndpoint}?colour=white");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<BaseResponse<IReadOnlyList<ProductDto>>>(JsonTestOptions.Default);
        body!.Data.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Get_by_unknown_colour_returns_empty_list()
    {
        var client = _factory.CreateClient();
        var token = await AuthHelper.LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(BearerScheme, token);

        var response = await client.GetAsync($"{ProductsEndpoint}?colour=NoSuchColour");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<BaseResponse<IReadOnlyList<ProductDto>>>(JsonTestOptions.Default);
        body!.Data.Should().BeEmpty();
    }
}
