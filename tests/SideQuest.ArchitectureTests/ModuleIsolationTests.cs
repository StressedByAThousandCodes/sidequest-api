using System.Reflection;
using NetArchTest.Rules;
using SideQuest.Modules.Geography.Contracts;

namespace SideQuest.ArchitectureTests;

public class ModuleIsolationTests
{
    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Api"];
    private static readonly string[] Modules = ["Geography", "Identity", "Exploration"];

    /// <summary>Every ordered pair of different modules, such as (Geography, Identity).</summary>
    public static IEnumerable<object[]> ModulePairs() =>
        from module in Modules
        from other in Modules
        where module != other
        select new object[] { module, other };

    /// <summary>
    /// A module may use another module's Contracts project, and nothing else of it.
    /// Contracts is not in the Layers list, so it is the only allowed way in.
    /// </summary>
    [Theory]
    [MemberData(nameof(ModulePairs))]
    public void Module_ShouldOnlyUseAnotherModulesContracts(string module, string otherModule)
    {
        var assemblies = Layers
            .Select(layer => Assembly.Load($"SideQuest.Modules.{module}.{layer}"))
            .ToArray();

        var forbidden = Layers
            .Select(layer => $"SideQuest.Modules.{otherModule}.{layer}")
            .ToArray();

        var result = Types.InAssemblies(assemblies)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, FailingTypes(result));
    }

    /// <summary>Contracts must stay a thin public front door, with no module internals.</summary>
    [Fact]
    public void Contracts_ShouldNotDependOnAnyModuleInternals()
    {
        var forbidden = Modules
            .SelectMany(module => Layers.Select(layer => $"SideQuest.Modules.{module}.{layer}"))
            .ToArray();

        var result = Types.InAssembly(typeof(AreaMatch).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, FailingTypes(result));
    }

    private static string FailingTypes(TestResult result) =>
        result.FailingTypeNames is null
            ? string.Empty
            : "Breaking the rule: " + string.Join(", ", result.FailingTypeNames);
}