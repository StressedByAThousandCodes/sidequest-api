using Microsoft.Extensions.DependencyInjection;

namespace SideQuest.Modules.Geography.Infrastructure;

/// <summary>
/// The single entry point the host uses to add the Geography module.
/// Everything the module needs (database, services) is registered here.
/// </summary>
public static class GeographyModule
{
    public static IServiceCollection AddGeographyModule(this IServiceCollection services)
    {
        return services;
    }
}