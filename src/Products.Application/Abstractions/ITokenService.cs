using Products.Application.Common;

namespace Products.Application.Abstractions;

public interface ITokenService
{
    string Issue(AuthenticatedUser user);
    DateTimeOffset GetExpiry(string token);
}
