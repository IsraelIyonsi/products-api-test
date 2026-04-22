using Products.Domain.Enums;

namespace Products.Application.Auth.Dtos;

public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, string Username, UserRole Role);
