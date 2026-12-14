namespace SideQuest.Modules.Geography.Contracts;

/// <summary>
/// The area that a GPS point falls in. Level is the name of the area's level,
/// such as "Unit" or "Water", so other modules do not depend on Geography's internals.
/// </summary>
public sealed record AreaMatch(Guid Id, string Name, string Level, Guid? ParentId);

/// <summary>
/// The question other modules may ask Geography: "which area is this GPS point in?"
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