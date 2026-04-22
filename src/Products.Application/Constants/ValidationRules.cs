namespace Products.Application.Constants;

public static class ValidationRules
{
    public const int ProductNameMinLength = 1;
    public const int ProductNameMaxLength = 120;
    public const int ProductColourMinLength = 1;
    public const int ProductColourMaxLength = 40;
    public const decimal ProductPriceMin = 0m;
    public const decimal ProductPriceMax = 1_000_000m;
    public const int ProductPricePrecision = 18;
    public const int ProductPriceScale = 2;

    public const int UsernameMinLength = 3;
    public const int UsernameMaxLength = 64;
    public const int PasswordMinLength = 6;
    public const int PasswordMaxLength = 128;

    public const int PasswordHashMaxLength = 255;
    public const int UserRoleNameMaxLength = 32;
}
