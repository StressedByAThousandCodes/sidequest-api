using Microsoft.EntityFrameworkCore;
using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.Infrastructure.Persistence;

/// <summary>
/// The Geography module's database context. All its tables live in the
/// "geography" schema, so no other module shares them.
/// </summary>
public sealed class GeographyDbContext(DbContextOptions<GeographyDbContext> options)
    : DbContext(options)
{
    public const string Schema = "geography";

    public DbSet<Area> Areas => Set<Area>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GeographyDbContext).Assembly);
    }
}