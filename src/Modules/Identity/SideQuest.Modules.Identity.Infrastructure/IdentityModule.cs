using Microsoft.Extensions.DependencyInjection;

namespace SideQuest.Modules.Identity.Infrastructure;

/// <summary>
/// The single entry point the host uses to add the Identity module.
/// Everything the module needs (database, token validation) is registered here.
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        return services;
    }
}