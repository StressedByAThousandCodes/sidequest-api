using SideQuest.BuildingBlocks.Domain;

namespace SideQuest.Modules.Identity.Domain.Users;

public static class UserErrors
{
    public static readonly Error ExternalIdRequired =
        new("User.ExternalIdRequired", "The sign-in provider's user ID is required.");

    public static readonly Error EmailRequired =
        new("User.EmailRequired", "An email address is required for email sign-in.");

    public static readonly Error InvalidEmail =
        new("User.InvalidEmail", "The email address is not valid.");

    public static readonly Error DisplayNameTooLong =
        new("User.DisplayNameTooLong", "Display name cannot be longer than 50 characters.");
}

/// <summary>
/// A person with a SideQuest account. All progress belongs to exactly one user.
/// </summary>
public sealed class User : Entity
{
    public const int MaxDisplayNameLength = 50;

    // Used by EF Core when loading from the database.
    private User()
    {
    }

    private User(
        Guid id,
        AuthProvider provider,
        string externalId,
        string? email,
        string displayName,
        DateTime createdAtUtc) : base(id)
    {
        Provider = provider;
        ExternalId = externalId;
        Email = email;
        DisplayName = displayName;
        CreatedAtUtc = createdAtUtc;
    }

    public AuthProvider Provider { get; private set; }

    /// <summary>The user's ID at the provider (the token subject), not our own ID.</summary>
    public string ExternalId { get; private set; } = string.Empty;

    /// <summary>Optional, because Apple can hide the real address.</summary>
    public string? Email { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static Result<User> Register(
        AuthProvider provider,
        string externalId,
        string? email,
        string? displayName,
        DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            return Result.Failure<User>(UserErrors.ExternalIdRequired);

        var cleanEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();

        if (provider == AuthProvider.Email && cleanEmail is null)
            return Result.Failure<User>(UserErrors.EmailRequired);

        if (cleanEmail is not null && !LooksLikeEmail(cleanEmail))
            return Result.Failure<User>(UserErrors.InvalidEmail);

        var cleanName = string.IsNullOrWhiteSpace(displayName)
            ? DefaultDisplayName(cleanEmail)
            : displayName.Trim();

        if (cleanName.Length > MaxDisplayNameLength)
            return Result.Failure<User>(UserErrors.DisplayNameTooLong);

        var user = new User(
            Guid.NewGuid(),
            provider,
            externalId.Trim(),
            cleanEmail,
            cleanName,
            nowUtc);

        return Result.Success(user);
    }

    private static string DefaultDisplayName(string? email) =>
        email is null ? "Explorer" : email[..email.IndexOf('@')];

    private static bool LooksLikeEmail(string email)
    {
        var at = email.IndexOf('@');
        return at > 0 && at == email.LastIndexOf('@') && at < email.Length - 1 && !email.Contains(' ');
    }
}