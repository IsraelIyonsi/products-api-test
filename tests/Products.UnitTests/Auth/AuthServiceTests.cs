using FluentAssertions;
using Moq;
using Products.Application.Abstractions;
using Products.Application.Auth.Dtos;
using Products.Application.Auth.Services;
using Products.Application.Auth.Validators;
using Products.Application.Common;
using Products.Domain.Entities;
using Products.Domain.Enums;

namespace Products.UnitTests.Auth;

public sealed class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly LoginRequestValidator _validator = new();

    private AuthService CreateSut() =>
        new(_users.Object, _hasher.Object, _tokens.Object, _validator);

    [Fact]
    public async Task LoginAsync_with_valid_credentials_returns_token()
    {
        var user = new User("admin", "hash", UserRole.Admin);
        _users.Setup(r => r.FindByUsernameAsync("admin", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("Admin#123", "hash")).Returns(true);
        _tokens.Setup(t => t.Issue(It.IsAny<AuthenticatedUser>())).Returns("jwt-token");
        _tokens.Setup(t => t.GetExpiry("jwt-token")).Returns(DateTimeOffset.UtcNow.AddMinutes(60));

        var response = await CreateSut().LoginAsync(new LoginRequest("admin", "Admin#123"));

        response.Success.Should().BeTrue();
        response.Data!.AccessToken.Should().Be("jwt-token");
        response.Data.Role.Should().Be(UserRole.Admin);
    }

    [Fact]
    public async Task LoginAsync_with_unknown_user_returns_unauthorized()
    {
        _users.Setup(r => r.FindByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var response = await CreateSut().LoginAsync(new LoginRequest("ghost", "Admin#123"));

        response.Success.Should().BeFalse();
        response.Status.Should().Be(ResponseStatus.Unauthorized);
    }

    [Fact]
    public async Task LoginAsync_with_wrong_password_returns_unauthorized()
    {
        var user = new User("admin", "hash", UserRole.Admin);
        _users.Setup(r => r.FindByUsernameAsync("admin", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var response = await CreateSut().LoginAsync(new LoginRequest("admin", "WrongPass"));

        response.Success.Should().BeFalse();
        response.Status.Should().Be(ResponseStatus.Unauthorized);
    }

    [Fact]
    public async Task LoginAsync_with_invalid_request_returns_validation_error()
    {
        var response = await CreateSut().LoginAsync(new LoginRequest("", ""));

        response.Status.Should().Be(ResponseStatus.ValidationError);
        _users.Verify(r => r.FindByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
