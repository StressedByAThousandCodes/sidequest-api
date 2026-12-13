using SideQuest.Modules.Geography.Infrastructure;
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
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("Health");

app.Run();

public partial class Program;