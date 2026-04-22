using System.ComponentModel.DataAnnotations;
using Products.Application.Constants;

namespace Products.Infrastructure.Auth;

public sealed class JwtSettings
{
    [Required, MinLength(AuthConstants.JwtMinKeyByteLength)]
    public string Key { get; set; } = default!;

    [Required]
    public string Issuer { get; set; } = default!;

    [Required]
    public string Audience { get; set; } = default!;

    [Range(AuthConstants.JwtMinAccessTokenMinutes, AuthConstants.JwtMaxAccessTokenMinutes)]
    public int AccessTokenMinutes { get; set; } = AuthConstants.JwtDefaultAccessTokenMinutes;
}
