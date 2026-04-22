using Microsoft.EntityFrameworkCore;
using Products.Application.Abstractions;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : GenericRepository<User, int>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
}
