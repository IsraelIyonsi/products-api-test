using FluentValidation;
using Products.Application.Abstractions;
using Products.Application.Auth.Dtos;
using Products.Application.Common;
using Products.Application.Constants;

namespace Products.Application.Auth.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IValidator<LoginRequest> _validator;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IValidator<LoginRequest> validator)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _validator = validator;
    }

    public async Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BaseResponse<LoginResponse>.ValidationFailure(validation);
        }

        var user = await _users.FindByUsernameAsync(request.Username, cancellationToken);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return BaseResponse<LoginResponse>.Unauthorized(Messages.InvalidCredentials);
        }

        var principal = new AuthenticatedUser(user.Id, user.Username, user.Role);
        var token = _tokenService.Issue(principal);
        var expires = _tokenService.GetExpiry(token);

        var payload = new LoginResponse(token, expires, user.Username, user.Role);
        return BaseResponse<LoginResponse>.Ok(payload, Messages.AuthenticationSucceeded);
    }
}
