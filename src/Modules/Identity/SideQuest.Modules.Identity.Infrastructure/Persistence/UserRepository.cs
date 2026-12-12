using Microsoft.EntityFrameworkCore;
using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Infrastructure.Persistence;

internal sealed class UserRepository(IdentityDbContext db) : IUserRepository
{
    public Task<User?> GetByProviderAsync(
        AuthProvider provider,
        string externalId,
        CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(
            u => u.Provider == provider && u.ExternalId == externalId,
            cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
    }
}