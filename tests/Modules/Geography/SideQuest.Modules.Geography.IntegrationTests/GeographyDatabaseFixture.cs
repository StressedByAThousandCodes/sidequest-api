using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SideQuest.Modules.Geography.Infrastructure;
using SideQuest.Modules.Geography.Infrastructure.Persistence;

namespace SideQuest.Modules.Geography.IntegrationTests;

/// <summary>
/// Shared setup for integration tests: the real Geography services pointed at the
/// "sidequest_test" database, with the migration applied and fake areas seeded once.
/// </summary>
public sealed class GeographyDatabaseFixture : IAsyncLifetime
{
    /// <summary>
    /// A made-up point used only by tests. Test Barangay A is a box of about 1.1 km
    /// centered here, B sits just east of A, and C just north of A.
    /// </summary>
    public const double CenterLatitude = 14.5;
    public const double CenterLongitude = 121.0;

    /// <summary>Half the width of a test barangay, in degrees (matches the seeder).</summary>
    public const double Half = 0.005;

    private ServiceProvider? _provider;

    public async Task InitializeAsync()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("SIDEQUEST_TEST_CONNECTION")
            ?? $"Host=localhost;Port=5432;Database=sidequest_test;Username={Environment.UserName}";

        var services = new ServiceCollection();
        services.AddGeographyModule(connectionString);
        _provider = services.BuildServiceProvider();

        await using var scope = _provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<GeographyDbContext>();

        await db.Database.MigrateAsync();

        // Empties the test database's areas table (never the development one).
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE geography.areas");

        await DevAreaSeeder.SeedAsync(db, CenterLatitude, CenterLongitude);
    }

    /// <summary>A fresh scope, like one web request: its own DbContext and lookup.</summary>
    public AsyncServiceScope NewScope() => _provider!.CreateAsyncScope();

    public Task DisposeAsync()
    {
        _provider?.Dispose();
        return Task.CompletedTask;
    }
}