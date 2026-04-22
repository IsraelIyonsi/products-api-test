namespace Products.Application.Constants;

public static class AuthConstants
{
    public const string JwtConfigSection = "Jwt";
    public const int JwtMinKeyByteLength = 32;
    public const int JwtDefaultAccessTokenMinutes = 60;
    public const int JwtMinAccessTokenMinutes = 1;
    public const int JwtMaxAccessTokenMinutes = 1440;
    public const int BCryptWorkFactor = 12;

    public const string AuthorizationHeader = "Authorization";
    public const string BearerSchemeLower = "bearer";
    public const string JwtBearerFormat = "JWT";

    public static class Roles
    {
        public const string Admin = nameof(Admin);
        public const string Reader = nameof(Reader);
    }

    public static class Policies
    {
        public const string CanCreateProducts = nameof(CanCreateProducts);
        public const string CanReadProducts = nameof(CanReadProducts);
    }

    public static class Claims
    {
        public const string UserId = "uid";
        public const string Username = "username";
    }
}
