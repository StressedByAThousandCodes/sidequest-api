using System.Reflection;
using NetArchTest.Rules;

namespace SideQuest.ArchitectureTests;

public class ModuleIsolationTests
{
    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Api"];

    [Theory]
    [InlineData("Geography", "Identity")]
    [InlineData("Identity", "Geography")]
    public void Module_ShouldNotDependOnAnotherModule(string module, string otherModule)
    {
        var assemblies = Layers
            .Select(layer => Assembly.Load($"SideQuest.Modules.{module}.{layer}"))
            .ToArray();

        var result = Types.InAssemblies(assemblies)
            .ShouldNot()
            .HaveDependencyOn($"SideQuest.Modules.{otherModule}")
            .GetResult();

        var failing = result.FailingTypeNames is null
            ? string.Empty
            : "Breaking the rule: " + string.Join(", ", result.FailingTypeNames);

        Assert.True(result.IsSuccessful, failing);
    }
}