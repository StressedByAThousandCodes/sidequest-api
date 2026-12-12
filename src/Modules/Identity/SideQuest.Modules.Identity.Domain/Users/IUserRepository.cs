namespace SideQuest.Modules.Identity.Domain.Users;

/// <summary>
/// How the rest of the module finds and stores users.
/// The database implementation lives in the Infrastructure layer.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByProviderAsync(
        AuthProvider provider,
        string externalId,
        CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);
}