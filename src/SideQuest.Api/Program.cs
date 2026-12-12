using SideQuest.Modules.Geography.Infrastructure;
using SideQuest.Modules.Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddGeographyModule();


var connectionString = builder.Configuration.GetConnectionString("SideQuest")
    ?? "Host=localhost;Database=sidequest";
builder.Services.AddIdentityModule(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("Health");

app.Run();