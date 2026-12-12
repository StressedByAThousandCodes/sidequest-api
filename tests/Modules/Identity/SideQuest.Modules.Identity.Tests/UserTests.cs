using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Tests;

public class UserTests
{
    private static readonly DateTime Now = new(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Register_WithValidData_Succeeds_AndNormalizesInput()
    {
        var result = User.Register(
            AuthProvider.Google, "  g-123  ", "  Marvin@Example.com ", "  Marvin  ", Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(AuthProvider.Google, result.Value.Provider);
        Assert.Equal("g-123", result.Value.ExternalId);
        Assert.Equal("marvin@example.com", result.Value.Email);
        Assert.Equal("Marvin", result.Value.DisplayName);
        Assert.Equal(Now, result.Value.CreatedAtUtc);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_WithBlankExternalId_Fails(string externalId)
    {
        var result = User.Register(AuthProvider.Google, externalId, "a@b.com", "A", Now);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.ExternalIdRequired, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_EmailProviderWithoutEmail_Fails(string? email)
    {
        var result = User.Register(AuthProvider.Email, "e-1", email, "A", Now);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.EmailRequired, result.Error);
    }

    [Fact]
    public void Register_AppleWithoutEmail_Succeeds()
    {
        var result = User.Register(AuthProvider.Apple, "a-1", null, "A", Now);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value.Email);
    }

    [Theory]
    [InlineData("no-at-sign")]
    [InlineData("@nouser.com")]
    [InlineData("user@")]
    [InlineData("a@b@c.com")]
    [InlineData("us er@x.com")]
    public void Register_WithInvalidEmail_Fails(string email)
    {
        var result = User.Register(AuthProvider.Email, "e-1", email, "A", Now);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.InvalidEmail, result.Error);
    }

    [Fact]
    public void Register_WithoutDisplayName_UsesEmailPrefix()
    {
        var result = User.Register(AuthProvider.Email, "e-1", "Marvin@Example.com", null, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal("marvin", result.Value.DisplayName);
    }

    [Fact]
    public void Register_WithoutDisplayNameAndEmail_UsesExplorer()
    {
        var result = User.Register(AuthProvider.Apple, "a-1", null, null, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal("Explorer", result.Value.DisplayName);
    }

    [Fact]
    public void Register_WithTooLongDisplayName_Fails()
    {
        var name = new string('a', User.MaxDisplayNameLength + 1);

        var result = User.Register(AuthProvider.Google, "g-1", "a@b.com", name, Now);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.DisplayNameTooLong, result.Error);
    }

    [Fact]
    public void Register_WithMaxLengthDisplayName_Succeeds()
    {
        var name = new string('a', User.MaxDisplayNameLength);

        var result = User.Register(AuthProvider.Google, "g-1", "a@b.com", name, Now);

        Assert.True(result.IsSuccess);
    }
}