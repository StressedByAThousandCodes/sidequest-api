using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SideQuest.Modules.Identity.Application.Users;
using SideQuest.Modules.Identity.Domain.Users;
using SideQuest.Modules.Identity.Infrastructure.Persistence;

namespace SideQuest.Modules.Identity.IntegrationTests;

public class UserPersistenceTests(IdentityDatabaseFixture fixture)
    : IClassFixture<IdentityDatabaseFixture>, IAsyncLifetime
{
    private static readonly DateTime Now = new(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc);

    // Runs before each test so every test starts with an empty users table.
    public Task InitializeAsync() => fixture.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AddedUser_CanBeReadBack_WithAllFields()
    {
        var user = User.Register(
            AuthProvider.Google, "g-1", "Marvin@Example.com", "Marvin", Now).Value;

        await using (var writeScope = fixture.NewScope())
        {
            var repo = writeScope.ServiceProvider.GetRequiredService<IUserRepository>();
            await repo.AddAsync(user);
        }

        // A separate scope means a separate DbContext, so this really reads from the database.
        await using var readScope = fixture.NewScope();
        var loaded = await readScope.ServiceProvider
            .GetRequiredService<IUserRepository>()
            .GetByProviderAsync(AuthProvider.Google, "g-1");

        Assert.NotNull(loaded);
        Assert.Equal(user.Id, loaded.Id);
        Assert.Equal(AuthProvider.Google, loaded.Provider);
        Assert.Equal("marvin@example.com", loaded.Email);
        Assert.Equal("Marvin", loaded.DisplayName);
        Assert.Equal(Now, loaded.CreatedAtUtc);
    }

    [Fact]
    public async Task UnknownUser_IsNotFound()
    {
        await using var scope = fixture.NewScope();

        var loaded = await scope.ServiceProvider
            .GetRequiredService<IUserRepository>()
            .GetByProviderAsync(AuthProvider.Apple, "does-not-exist");

        Assert.Null(loaded);
    }

    [Fact]
    public async Task RegisterUser_FirstSignInCreates_RepeatSignInReturnsSameUser()
    {
        var command = new RegisterUserCommand(AuthProvider.Apple, "a-1", null, null);

        await using var firstScope = fixture.NewScope();
        var first = await firstScope.ServiceProvider
            .GetRequiredService<RegisterUserHandler>()
            .HandleAsync(command);

        await using var secondScope = fixture.NewScope();
        var second = await secondScope.ServiceProvider
            .GetRequiredService<RegisterUserHandler>()
            .HandleAsync(command);

        Assert.True(first.Value.IsNew);
        Assert.False(second.Value.IsNew);
        Assert.Equal(first.Value.Id, second.Value.Id);

        await using var checkScope = fixture.NewScope();
        var db = checkScope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        Assert.Equal(1, await db.Users.CountAsync());
    }

    [Fact]
    public async Task Database_RejectsTwoUsersWithTheSameProviderAccount()
    {
        var one = User.Register(AuthProvider.Google, "dup-1", null, null, Now).Value;
        var two = User.Register(AuthProvider.Google, "dup-1", null, null, Now).Value;

        await using var scope = fixture.NewScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        db.Users.AddRange(one, two);

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}