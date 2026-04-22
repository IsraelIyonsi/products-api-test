namespace Products.Application.Common;

public enum ResponseStatus
{
    Success = 0,
    Created = 1,
    ValidationError = 2,
    NotFound = 3,
    Unauthorized = 4,
    Forbidden = 5,
    Conflict = 6,
    ServerError = 7
}
