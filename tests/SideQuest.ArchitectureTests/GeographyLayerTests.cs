using System.Reflection;
using NetArchTest.Rules;
using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.ArchitectureTests;

public class GeographyLayerTests
{
    private const string Application = "SideQuest.Modules.Geography.Application";
    private const string Infrastructure = "SideQuest.Modules.Geography.Infrastructure";
    private const string Api = "SideQuest.Modules.Geography.Api";

    private static readonly Assembly DomainAssembly = typeof(Area).Assembly;

    // The Application assembly has no types yet, so load it by name.
    private static readonly Assembly ApplicationAssembly = Assembly.Load(Application);

    [Fact]
    public void Domain_ShouldNotDependOnOuterLayers()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(Application, Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, FailingTypes(result));
    }

    [Fact]
    public void Domain_ShouldNotDependOnDatabaseOrSpatialLibraries()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Npgsql", "NetTopologySuite")
            .GetResult();

        Assert.True(result.IsSuccessful, FailingTypes(result));
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrApi()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, FailingTypes(result));
    }

    private static string FailingTypes(TestResult result) =>
        result.FailingTypeNames is null
            ? string.Empty
            : "Breaking the rule: " + string.Join(", ", result.FailingTypeNames);
}