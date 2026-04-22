using Products.Domain.Entities;

namespace Products.Application.Abstractions;

public interface IUserRepository : IGenericRepository<User, int>
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
