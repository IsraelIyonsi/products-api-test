using System.Text.Json;
using System.Text.Json.Serialization;

namespace Products.IntegrationTests.Fixtures;

public static class JsonTestOptions
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
}
