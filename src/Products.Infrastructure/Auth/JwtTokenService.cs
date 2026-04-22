using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Products.Application.Abstractions;
using Products.Application.Common;
using Products.Application.Constants;

namespace Products.Infrastructure.Auth;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly TimeProvider _clock;
    private readonly JwtSecurityTokenHandler _handler = new();

    public JwtTokenService(IOptions<JwtSettings> settings, TimeProvider clock)
    {
        _settings = settings.Value;
        _clock = clock;
    }

    public string Issue(AuthenticatedUser user)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(_settings.AccessTokenMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(AuthConstants.Claims.UserId, user.Id.ToString()),
            new Claim(AuthConstants.Claims.Username, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        var keyBytes = Encoding.UTF8.GetBytes(_settings.Key);
        var credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return _handler.WriteToken(token);
    }

    public DateTimeOffset GetExpiry(string token)
    {
        var jwt = _handler.ReadJwtToken(token);
        return new DateTimeOffset(jwt.ValidTo, TimeSpan.Zero);
    }
}
