using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SideQuest.Modules.Identity.Infrastructure;
using SideQuest.Modules.Identity.Infrastructure.Persistence;

namespace SideQuest.Modules.Identity.IntegrationTests;

/// <summary>
/// Shared setup for integration tests: the real Identity services pointed at the
/// "sidequest_test" database, with the migration applied once.
/// </summary>
public sealed class IdentityDatabaseFixture : IDisposable
{
    private readonly ServiceProvider _provider;

    public IdentityDatabaseFixture()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("SIDEQUEST_TEST_CONNECTION")
            ?? $"Host=localhost;Port=5432;Database=sidequest_test;Username={Environment.UserName}";

        var services = new ServiceCollection();
        services.AddIdentityModule(connectionString);
        _provider = services.BuildServiceProvider();

        using var scope = _provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IdentityDbContext>().Database.Migrate();
    }

    /// <summary>A fresh scope, like one web request: its own DbContext and handler.</summary>
    public AsyncServiceScope NewScope() => _provider.CreateAsyncScope();

    /// <summary>Empties the users table so each test starts clean.</summary>
    public async Task ResetAsync()
    {
        await using var scope = NewScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        await db.Users.ExecuteDeleteAsync();
    }

    public void Dispose() => _provider.Dispose();
}