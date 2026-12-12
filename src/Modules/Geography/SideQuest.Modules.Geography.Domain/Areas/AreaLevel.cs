namespace SideQuest.Modules.Geography.Domain.Areas;

/// <summary>
/// The level of an area in the boundary hierarchy.
/// Only Unit and Water areas can be unlocked by visiting; the others
/// are parents that show progress built from their children.
/// </summary>
public enum AreaLevel
{
    /// <summary>Smallest unlockable subdivision, such as a barangay or district.</summary>
    Unit = 1,
    Municipality = 2,
    City = 3,
    Province = 4,
    Region = 5,
    Country = 6,

    /// <summary>A lake, bay or sea. Unlocked as one when visited.</summary>
    Water = 7
}