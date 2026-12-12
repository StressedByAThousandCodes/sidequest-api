using SideQuest.BuildingBlocks.Domain;
using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Application.Users;

/// <summary>
/// Runs the "register user" use case: return the existing account for this
/// sign-in, or create a new one the first time.
/// </summary>
public sealed class RegisterUserHandler(IUserRepository users, TimeProvider clock)
{
    public async Task<Result<UserResponse>> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var existing = await users.GetByProviderAsync(
            command.Provider, command.ExternalId.Trim(), cancellationToken);

        if (existing is not null)
            return Result.Success(ToResponse(existing, isNew: false));

        var registration = User.Register(
            command.Provider,
            command.ExternalId,
            command.Email,
            command.DisplayName,
            clock.GetUtcNow().UtcDateTime);

        if (registration.IsFailure)
            return Result.Failure<UserResponse>(registration.Error);

        // The repository saves the user when it is added.
        await users.AddAsync(registration.Value, cancellationToken);

        return Result.Success(ToResponse(registration.Value, isNew: true));
    }

    private static UserResponse ToResponse(User user, bool isNew) =>
        new(user.Id, user.DisplayName, user.Email, isNew);
}