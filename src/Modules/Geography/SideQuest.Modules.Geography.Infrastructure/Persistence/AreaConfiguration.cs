using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetTopologySuite.Geometries;
using SideQuest.Modules.Geography.Domain.Areas;

namespace SideQuest.Modules.Geography.Infrastructure.Persistence;

internal sealed class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    /// <summary>Name of the hidden boundary column. It is not a property on Area.</summary>
    public const string BoundaryProperty = "Boundary";

    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("areas");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.ParentId);

        // Stored as readable text ("Unit") instead of a number.
        builder.Property(a => a.Level)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.CountryCode)
            .HasMaxLength(2)
            .IsFixedLength()
            .IsRequired();

        builder.Property(a => a.LandAreaKm2)
            .IsRequired();

        // The boundary shape: a hidden column that exists only in the database model.
        // SRID 4326 is the standard longitude/latitude system used by GPS.
        builder.Property<MultiPolygon>(BoundaryProperty)
            .HasColumnType("geometry(MultiPolygon, 4326)")
            .IsRequired();

        // A spatial index makes "which area contains this point?" fast.
        builder.HasIndex(BoundaryProperty).HasMethod("gist");

        builder.HasIndex(a => a.ParentId);
        builder.HasIndex(a => a.Level);

        // An area's parent must exist, and a parent cannot be deleted while it has children.
        builder.HasOne<Area>()
            .WithMany()
            .HasForeignKey(a => a.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Computed from Level, never stored.
        builder.Ignore(a => a.IsWater);
        builder.Ignore(a => a.IsUnlockable);

        // Domain events only live in memory and are never stored.
        builder.Ignore(a => a.DomainEvents);
    }
}