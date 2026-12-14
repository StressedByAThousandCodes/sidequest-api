using Microsoft.Extensions.DependencyInjection;
using SideQuest.Modules.Geography.Application.Areas;
using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.IntegrationTests;

public class AreaLookupTests(GeographyDatabaseFixture fixture)
    : IClassFixture<GeographyDatabaseFixture>
{
    private const double Lat = GeographyDatabaseFixture.CenterLatitude;
    private const double Lon = GeographyDatabaseFixture.CenterLongitude;
    private const double Half = GeographyDatabaseFixture.Half;

    private async Task<AreaMatch?> FindAsync(double latitude, double longitude)
    {
        // A fresh scope means a fresh DbContext, like one web request.
        await using var scope = fixture.NewScope();
        var lookup = scope.ServiceProvider.GetRequiredService<IAreaLookup>();
        return await lookup.FindUnlockableAreaAsync(latitude, longitude);
    }

    [Fact]
    public async Task CenterPoint_IsInsideBarangayA()
    {
        var match = await FindAsync(Lat, Lon);

        Assert.NotNull(match);
        Assert.Equal("Test Barangay A", match.Name);
    }

    [Fact]
    public async Task PointEastOfA_IsInsideBarangayB()
    {
        var match = await FindAsync(Lat, Lon + 2 * Half);

        Assert.NotNull(match);
        Assert.Equal("Test Barangay B", match.Name);
    }

    [Fact]
    public async Task PointNorthOfA_IsInsideBarangayC()
    {
        var match = await FindAsync(Lat + 2 * Half, Lon);

        Assert.NotNull(match);
        Assert.Equal("Test Barangay C", match.Name);
    }

    [Fact]
    public async Task Match_IsAUnit_WithTheCityAsParent()
    {
        var a = await FindAsync(Lat, Lon);
        var b = await FindAsync(Lat, Lon + 2 * Half);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.Equal(AreaLevel.Unit, a.Level);
        Assert.NotNull(a.ParentId);
        Assert.Equal(a.ParentId, b.ParentId);
    }

    [Fact]
    public async Task PointInsideOnlyTheCity_FindsNothing()
    {
        // Inside "Test City" but east of every barangay. Cities never unlock as a whole.
        var match = await FindAsync(Lat, Lon + 0.025);

        Assert.Null(match);
    }

    [Fact]
    public async Task PointOutsideEveryArea_FindsNothing()
    {
        var match = await FindAsync(10.0, 125.0);

        Assert.Null(match);
    }

    [Theory]
    [InlineData(91.0, 0.0)]
    [InlineData(-91.0, 0.0)]
    [InlineData(0.0, 181.0)]
    [InlineData(0.0, -181.0)]
    [InlineData(double.NaN, 0.0)]
    [InlineData(0.0, double.NaN)]
    public async Task InvalidCoordinates_FindNothing(double latitude, double longitude)
    {
        var match = await FindAsync(latitude, longitude);

        Assert.Null(match);
    }

    [Fact]
    public async Task PointOnTheSharedEdge_GivesOneStableNeighbour()
    {
        // Exactly on the border between A and B: both touch it.
        var first = await FindAsync(Lat, Lon + Half);
        var second = await FindAsync(Lat, Lon + Half);

        Assert.NotNull(first);
        Assert.Contains(first.Name, new[] { "Test Barangay A", "Test Barangay B" });
        Assert.Equal(first.Id, second?.Id);
    }
}