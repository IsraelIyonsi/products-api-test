namespace Products.Application.Common;

public enum ErrorCode
{
    None = 0,
    ValidationFailed = 1,
    InvalidCredentials = 2,
    ResourceNotFound = 3,
    Unexpected = 99
}
