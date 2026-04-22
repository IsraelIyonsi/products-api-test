using FluentAssertions;
using Products.Application.Auth.Dtos;
using Products.Application.Auth.Validators;
using Products.Application.Constants;

namespace Products.UnitTests.Auth;

public sealed class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _sut = new();

    [Fact]
    public void Valid_request_passes()
    {
        var request = new LoginRequest("admin", "Admin#123");

        var result = _sut.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Admin#123")]
    [InlineData("ab", "Admin#123")]
    public void Short_username_fails(string username, string password)
    {
        var result = _sut.Validate(new LoginRequest(username, password));

        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("admin", "")]
    [InlineData("admin", "12345")]
    public void Short_password_fails(string username, string password)
    {
        var result = _sut.Validate(new LoginRequest(username, password));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Over_max_username_fails()
    {
        var longName = new string('a', ValidationRules.UsernameMaxLength + 1);

        var result = _sut.Validate(new LoginRequest(longName, "Admin#123"));

        result.IsValid.Should().BeFalse();
    }
}
