using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SideQuest.Api.Tests;

/// <summary>Starts the whole API in memory, in a chosen environment.</summary>
public abstract class ApiFactory(string environment) : WebApplicationFactory<Program>
{
    static ApiFactory()
    {
        // Point the API at the test database, never at the development one.
        var connectionString =
            Environment.GetEnvironmentVariable("SIDEQUEST_TEST_CONNECTION")
            ?? $"Host=localhost;Port=5432;Database=sidequest_test;Username={Environment.UserName}";

        Environment.SetEnvironmentVariable("ConnectionStrings__SideQuest", connectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseEnvironment(environment);
}

public sealed class DevelopmentApiFactory() : ApiFactory("Development");

public sealed class ProductionApiFactory() : ApiFactory("Production");

public class DevSignInEnvironmentTests(DevelopmentApiFactory development, ProductionApiFactory production)
    : IClassFixture<DevelopmentApiFactory>, IClassFixture<ProductionApiFactory>
{
    private static object NewSignIn() => new
    {
        provider = "Google",
        externalId = $"test-{Guid.NewGuid()}",
        displayName = "Test User"
    };

    [Fact]
    public async Task DevSignIn_InDevelopment_CreatesUser()
    {
        var response = await development.CreateClient()
            .PostAsJsonAsync("/auth/dev-sign-in", NewSignIn());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task DevSignIn_InProduction_DoesNotExist()
    {
        var response = await production.CreateClient()
            .PostAsJsonAsync("/auth/dev-sign-in", NewSignIn());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Health_InProduction_IsOk()
    {
        var response = await production.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}