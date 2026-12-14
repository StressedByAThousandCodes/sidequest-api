using SideQuest.Modules.Geography.Infrastructure;
using SideQuest.Modules.Geography.Infrastructure.Persistence;
using SideQuest.Modules.Identity.Api;
using SideQuest.Modules.Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("SideQuest")
    ?? "Host=localhost;Database=sidequest";

builder.Services.AddGeographyModule(connectionString);
builder.Services.AddIdentityModule(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // DEVELOPMENT ONLY: signs a user in without verifying any token.
    app.MapDevSignInEndpoint();

    // DEVELOPMENT ONLY: fake test areas around a point kept in user secrets.
    var seedLatitude = app.Configuration.GetValue<double?>("DevSeed:CenterLatitude");
    var seedLongitude = app.Configuration.GetValue<double?>("DevSeed:CenterLongitude");

    if (seedLatitude is not null && seedLongitude is not null)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<GeographyDbContext>();
            var seeded = await DevAreaSeeder.SeedAsync(db, seedLatitude.Value, seedLongitude.Value);

            app.Logger.LogInformation(
                seeded
                    ? "Seeded development test areas."
                    : "Development test areas already exist; nothing seeded.");
        }
        catch (Exception ex)
        {
            // The API should still start if the database is not ready.
            app.Logger.LogWarning(ex, "Could not seed development test areas.");
        }
    }
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("Health");

app.Run();

public partial class Program;