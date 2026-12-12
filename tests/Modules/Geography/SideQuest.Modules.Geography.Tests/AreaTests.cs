using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.Tests;

public class AreaTests
{
    private static readonly Guid SomeParentId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_Succeeds_AndNormalizesInput()
    {
        var result = Area.Create(SomeParentId, AreaLevel.Unit, "  Culiat  ", "ph", 2.4);

        Assert.True(result.IsSuccess);
        Assert.Equal("Culiat", result.Value.Name);
        Assert.Equal("PH", result.Value.CountryCode);
        Assert.Equal(SomeParentId, result.Value.ParentId);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_Fails(string name)
    {
        var result = Area.Create(SomeParentId, AreaLevel.Unit, name, "PH", 1);

        Assert.True(result.IsFailure);
        Assert.Equal(AreaErrors.NameRequired, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("P")]
    [InlineData("PHL")]
    public void Create_WithInvalidCountryCode_Fails(string countryCode)
    {
        var result = Area.Create(SomeParentId, AreaLevel.Unit, "Culiat", countryCode, 1);

        Assert.True(result.IsFailure);
        Assert.Equal(AreaErrors.InvalidCountryCode, result.Error);
    }

    [Fact]
    public void Create_WithNegativeLandArea_Fails()
    {
        var result = Area.Create(SomeParentId, AreaLevel.Unit, "Culiat", "PH", -1);

        Assert.True(result.IsFailure);
        Assert.Equal(AreaErrors.InvalidLandArea, result.Error);
    }

    [Fact]
    public void Create_CountryWithParent_Fails()
    {
        var result = Area.Create(SomeParentId, AreaLevel.Country, "Philippines", "PH", 300000);

        Assert.True(result.IsFailure);
        Assert.Equal(AreaErrors.CountryHasNoParent, result.Error);
    }

    [Fact]
    public void Create_CountryWithoutParent_Succeeds()
    {
        var result = Area.Create(null, AreaLevel.Country, "Philippines", "PH", 300000);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Create_NonCountryWithoutParent_Fails()
    {
        var result = Area.Create(null, AreaLevel.Unit, "Culiat", "PH", 1);

        Assert.True(result.IsFailure);
        Assert.Equal(AreaErrors.ParentRequired, result.Error);
    }

    [Theory]
    [InlineData(AreaLevel.Unit, true)]
    [InlineData(AreaLevel.Water, true)]
    [InlineData(AreaLevel.Municipality, false)]
    [InlineData(AreaLevel.City, false)]
    [InlineData(AreaLevel.Province, false)]
    [InlineData(AreaLevel.Region, false)]
    public void IsUnlockable_OnlyForUnitsAndWater(AreaLevel level, bool expected)
    {
        var area = Area.Create(SomeParentId, level, "Sample", "PH", 1).Value;

        Assert.Equal(expected, area.IsUnlockable);
    }
}