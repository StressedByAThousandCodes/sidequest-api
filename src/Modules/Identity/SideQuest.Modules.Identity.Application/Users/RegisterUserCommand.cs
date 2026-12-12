using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Application.Users;

/// <summary>
/// "This person signed in with this provider." If they have no account yet, one is created.
/// </summary>
public sealed record RegisterUserCommand(
    AuthProvider Provider,
    string ExternalId,
    string? Email,
    string? DisplayName);

/// <summary>What the caller gets back. IsNew is true only on the first sign-in.</summary>
public sealed record UserResponse(
    Guid Id,
    string DisplayName,
    string? Email,
    bool IsNew);