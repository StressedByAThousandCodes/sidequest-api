using SideQuest.Modules.Identity.Application.Users;
using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Tests;

public class RegisterUserHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static (RegisterUserHandler Handler, FakeUserRepository Repo) Create()
    {
        var repo = new FakeUserRepository();
        return (new RegisterUserHandler(repo, new FixedTimeProvider(Now)), repo);
    }

    [Fact]
    public async Task FirstSignIn_CreatesAccount()
    {
        var (handler, repo) = Create();

        var result = await handler.HandleAsync(
            new RegisterUserCommand(AuthProvider.Google, "g-1", "a@b.com", "Marvin"));

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsNew);
        Assert.Equal("Marvin", result.Value.DisplayName);

        var saved = Assert.Single(repo.Users);
        Assert.Equal(result.Value.Id, saved.Id);
        Assert.Equal(Now.UtcDateTime, saved.CreatedAtUtc);
    }

    [Fact]
    public async Task RepeatSignIn_ReturnsSameAccount()
    {
        var (handler, repo) = Create();
        var command = new RegisterUserCommand(AuthProvider.Google, "g-1", "a@b.com", "Marvin");

        var first = await handler.HandleAsync(command);
        var second = await handler.HandleAsync(command);

        Assert.True(second.IsSuccess);
        Assert.False(second.Value.IsNew);
        Assert.Equal(first.Value.Id, second.Value.Id);
        Assert.Single(repo.Users);
    }

    [Fact]
    public async Task ExternalId_IsMatchedIgnoringSurroundingSpaces()
    {
        var (handler, repo) = Create();

        await handler.HandleAsync(new RegisterUserCommand(AuthProvider.Google, "g-1", null, null));
        var second = await handler.HandleAsync(
            new RegisterUserCommand(AuthProvider.Google, "  g-1  ", null, null));

        Assert.False(second.Value.IsNew);
        Assert.Single(repo.Users);
    }

    [Fact]
    public async Task SameExternalIdAtDifferentProviders_CreatesSeparateAccounts()
    {
        var (handler, repo) = Create();

        var google = await handler.HandleAsync(
            new RegisterUserCommand(AuthProvider.Google, "x-1", null, null));
        var apple = await handler.HandleAsync(
            new RegisterUserCommand(AuthProvider.Apple, "x-1", null, null));

        Assert.True(google.Value.IsNew);
        Assert.True(apple.Value.IsNew);
        Assert.NotEqual(google.Value.Id, apple.Value.Id);
        Assert.Equal(2, repo.Users.Count);
    }

    [Fact]
    public async Task InvalidCommand_FailsAndSavesNothing()
    {
        var (handler, repo) = Create();

        var result = await handler.HandleAsync(
            new RegisterUserCommand(AuthProvider.Email, "e-1", null, null));

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.EmailRequired, result.Error);
        Assert.Empty(repo.Users);
    }
}