using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SideQuest.Modules.Geography.Application.Areas;
using SideQuest.Modules.Geography.Infrastructure.Persistence;

namespace SideQuest.Modules.Geography.Infrastructure;

/// <summary>
/// The single entry point the host uses to add the Geography module.
/// Everything the module needs (database, services) is registered here.
/// </summary>
public static class GeographyModule
{
    public static IServiceCollection AddGeographyModule(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<GeographyDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.UseNetTopologySuite();
                npgsql.MigrationsHistoryTable("__ef_migrations_history", GeographyDbContext.Schema);
            }));

        services.AddScoped<IAreaLookup, AreaLookup>();

        return services;
    }
}