using Products.Application.Auth.Dtos;
using Products.Application.Common;

namespace Products.Application.Abstractions;

public interface IAuthService
{
    Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
