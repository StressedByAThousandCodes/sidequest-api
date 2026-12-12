using Microsoft.EntityFrameworkCore;
using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Infrastructure.Persistence;

/// <summary>
/// The Identity module's database context. All its tables live in the
/// "identity" schema, so no other module shares them.
/// </summary>
public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options)
    : DbContext(options)
{
    public const string Schema = "identity";

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}