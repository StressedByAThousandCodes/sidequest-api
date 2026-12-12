namespace SideQuest.Modules.Identity.Domain.Users;

/// <summary>How the user signs in.</summary>
public enum AuthProvider
{
    Apple = 1,
    Google = 2,
    Email = 3
}