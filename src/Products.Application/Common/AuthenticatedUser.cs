using Products.Domain.Enums;

namespace Products.Application.Common;

public sealed record AuthenticatedUser(int Id, string Username, UserRole Role);
