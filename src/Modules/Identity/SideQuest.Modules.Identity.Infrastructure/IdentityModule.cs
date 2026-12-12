using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SideQuest.Modules.Identity.Application.Users;
using SideQuest.Modules.Identity.Domain.Users;
using SideQuest.Modules.Identity.Infrastructure.Persistence;

namespace SideQuest.Modules.Identity.Infrastructure;

/// <summary>
/// The single entry point the host uses to add the Identity module.
/// Everything the module needs (database, repository, use cases) is registered here.
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", IdentityDbContext.Schema)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<RegisterUserHandler>();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}