using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.Application.Areas;

/// <summary>The area that a GPS point falls in.</summary>
public sealed record AreaMatch(Guid Id, string Name, AreaLevel Level, Guid? ParentId);

/// <summary>
/// Answers "which area is this GPS point in?" The database implementation
/// (PostGIS) lives in the Infrastructure layer.
/// </summary>
public interface IAreaLookup
{
    /// <summary>
    /// Finds the unlockable area (a unit such as a barangay, or a water body)
    /// that contains the point. Returns null when the point is outside every
    /// known area, or only inside parent levels such as a whole city.
    /// </summary>
    Task<AreaMatch?> FindUnlockableAreaAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);
}