using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.Infrastructure.Persistence;

/// <summary>
/// DEVELOPMENT ONLY. Builds a small fake area hierarchy around a point so the
/// "which area contains this point?" lookup can be tried before real boundary data exists.
/// It does nothing if any area already exists, so it can never overwrite real data.
/// </summary>
public static class DevAreaSeeder
{
    // SRID 4326 is the longitude/latitude system GPS uses, matching the database column.
    private static readonly GeometryFactory Factory = new(new PrecisionModel(), 4326);

    private const double Half = 0.005; // about 550 m, so each test barangay is about 1.1 km wide

    /// <returns>True if areas were created, false if some already existed.</returns>
    public static async Task<bool> SeedAsync(
        GeographyDbContext db,
        double centerLatitude,
        double centerLongitude,
        CancellationToken cancellationToken = default)
    {
        if (centerLatitude is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(centerLatitude));
        if (centerLongitude is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(centerLongitude));

        if (await db.Areas.AnyAsync(cancellationToken))
            return false;

        var lat = centerLatitude;
        var lon = centerLongitude;

        var country = await AddAsync(db, null, AreaLevel.Country, "Test Country",
            lat, Box(lon - 1.0, lat - 1.0, lon + 1.0, lat + 1.0), cancellationToken);

        var region = await AddAsync(db, country.Id, AreaLevel.Region, "Test Region",
            lat, Box(lon - 0.1, lat - 0.1, lon + 0.1, lat + 0.1), cancellationToken);

        var city = await AddAsync(db, region.Id, AreaLevel.City, "Test City",
            lat, Box(lon - 0.02, lat - 0.02, lon + 0.03, lat + 0.03), cancellationToken);

        // A is centered on the given point. B sits just east of A, and C just north of A.
        await AddAsync(db, city.Id, AreaLevel.Unit, "Test Barangay A",
            lat, Box(lon - Half, lat - Half, lon + Half, lat + Half), cancellationToken);

        await AddAsync(db, city.Id, AreaLevel.Unit, "Test Barangay B",
            lat, Box(lon + Half, lat - Half, lon + 3 * Half, lat + Half), cancellationToken);

        await AddAsync(db, city.Id, AreaLevel.Unit, "Test Barangay C",
            lat, Box(lon - Half, lat + Half, lon + Half, lat + 3 * Half), cancellationToken);

        return true;
    }

    private static async Task<Area> AddAsync(
        GeographyDbContext db,
        Guid? parentId,
        AreaLevel level,
        string name,
        double latitude,
        MultiPolygon boundary,
        CancellationToken cancellationToken)
    {
        var created = Area.Create(parentId, level, name, "PH", ApproxLandAreaKm2(boundary, latitude));
        if (created.IsFailure)
            throw new InvalidOperationException(created.Error.Description);

        var area = created.Value;
        db.Areas.Add(area);

        // The boundary lives in a hidden column, so it is set through the entry, not on Area.
        db.Entry(area)
            .Property<MultiPolygon>(AreaConfiguration.BoundaryProperty)
            .CurrentValue = boundary;

        // Saved one level at a time so a parent always exists before its children.
        await db.SaveChangesAsync(cancellationToken);
        return area;
    }

    private static MultiPolygon Box(double west, double south, double east, double north)
    {
        var ring = Factory.CreateLinearRing(new[]
        {
            new Coordinate(west, south),
            new Coordinate(east, south),
            new Coordinate(east, north),
            new Coordinate(west, north),
            new Coordinate(west, south),
        });

        return Factory.CreateMultiPolygon(new[] { Factory.CreatePolygon(ring) });
    }

    /// <summary>Rough size of a rectangle in square kilometres. Good enough for test data.</summary>
    private static double ApproxLandAreaKm2(MultiPolygon boundary, double latitude)
    {
        var box = boundary.EnvelopeInternal;
        var widthKm = (box.MaxX - box.MinX) * 111.32 * Math.Cos(latitude * Math.PI / 180);
        var heightKm = (box.MaxY - box.MinY) * 110.57;
        return Math.Round(widthKm * heightKm, 2);
    }
}