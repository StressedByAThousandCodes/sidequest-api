using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SideQuest.Modules.Geography.Contracts;
using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.Infrastructure.Persistence;

/// <summary>Answers "which area is this point in?" with a PostGIS spatial query.</summary>
internal sealed class AreaLookup(GeographyDbContext db) : IAreaLookup
{
    // SRID 4326 is the longitude/latitude system GPS uses, matching the database column.
    private static readonly GeometryFactory Factory = new(new PrecisionModel(), 4326);

    public async Task<AreaMatch?> FindUnlockableAreaAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        // Not a real GPS position (this also catches NaN). Nothing to find.
        if (!(latitude is >= -90 and <= 90) || !(longitude is >= -180 and <= 180))
            return null;

        // A point is (x = longitude, y = latitude), the reverse of how people say it.
        var point = Factory.CreatePoint(new Coordinate(longitude, latitude));

        // Only units and water bodies unlock by visiting. Cities, provinces and
        // countries are parents, so they are never returned. The spatial index
        // makes the Intersects check fast. If two areas touch at exactly the same
        // point, the smaller one wins, and then the lower Id, so the answer is stable.
        var found = await db.Areas
            .Where(a => (a.Level == AreaLevel.Unit || a.Level == AreaLevel.Water)
                && EF.Property<MultiPolygon>(a, AreaConfiguration.BoundaryProperty).Intersects(point))
            .OrderBy(a => a.LandAreaKm2)
            .ThenBy(a => a.Id)
            .Select(a => new { a.Id, a.Name, a.Level, a.ParentId })
            .FirstOrDefaultAsync(cancellationToken);

        return found is null
            ? null
            : new AreaMatch(found.Id, found.Name, found.Level.ToString(), found.ParentId);
    }
}