using SideQuest.BuildingBlocks.Domain;

namespace SideQuest.Modules.Geography.Domain.Areas;

public static class AreaErrors
{
    public static readonly Error NameRequired =
        new("Area.NameRequired", "An area needs a name.");

    public static readonly Error InvalidCountryCode =
        new("Area.InvalidCountryCode", "Country code must be 2 letters, such as PH.");

    public static readonly Error InvalidLandArea =
        new("Area.InvalidLandArea", "Land area cannot be negative.");

    public static readonly Error ParentRequired =
        new("Area.ParentRequired", "Every area except a country needs a parent.");

    public static readonly Error CountryHasNoParent =
        new("Area.CountryHasNoParent", "A country cannot have a parent.");
}

/// <summary>
/// A real-world place from the boundary hierarchy: a barangay, city, province, lake and so on.
/// </summary>
public sealed class Area : Entity
{
    // Used by EF Core when loading from the database.
    private Area()
    {
    }

    private Area(
        Guid id,
        Guid? parentId,
        AreaLevel level,
        string name,
        string countryCode,
        double landAreaKm2) : base(id)
    {
        ParentId = parentId;
        Level = level;
        Name = name;
        CountryCode = countryCode;
        LandAreaKm2 = landAreaKm2;
    }

    public Guid? ParentId { get; private set; }
    public AreaLevel Level { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string CountryCode { get; private set; } = string.Empty;
    public double LandAreaKm2 { get; private set; }

    public bool IsWater => Level == AreaLevel.Water;

    /// <summary>Only the smallest units and water bodies unlock by visiting.</summary>
    public bool IsUnlockable => Level is AreaLevel.Unit or AreaLevel.Water;

    public static Result<Area> Create(
        Guid? parentId,
        AreaLevel level,
        string name,
        string countryCode,
        double landAreaKm2)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Area>(AreaErrors.NameRequired);

        if (countryCode is null || countryCode.Length != 2)
            return Result.Failure<Area>(AreaErrors.InvalidCountryCode);

        if (landAreaKm2 < 0)
            return Result.Failure<Area>(AreaErrors.InvalidLandArea);

        if (level == AreaLevel.Country && parentId is not null)
            return Result.Failure<Area>(AreaErrors.CountryHasNoParent);

        if (level != AreaLevel.Country && parentId is null)
            return Result.Failure<Area>(AreaErrors.ParentRequired);

        var area = new Area(
            Guid.NewGuid(),
            parentId,
            level,
            name.Trim(),
            countryCode.ToUpperInvariant(),
            landAreaKm2);

        return Result.Success(area);
    }
}