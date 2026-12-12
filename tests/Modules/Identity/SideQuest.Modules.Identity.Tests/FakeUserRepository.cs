using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Tests;

/// <summary>An in-memory stand-in for the database, used only in tests.</summary>
public sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = [];

    public Task<User?> GetByProviderAsync(
        AuthProvider provider,
        string externalId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(
            Users.FirstOrDefault(u => u.Provider == provider && u.ExternalId == externalId));

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        Users.Add(user);
        return Task.CompletedTask;
    }
}