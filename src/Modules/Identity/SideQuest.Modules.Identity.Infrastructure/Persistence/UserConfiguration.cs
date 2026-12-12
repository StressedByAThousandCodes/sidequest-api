using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Infrastructure.Persistence;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        // Stored as readable text ("Google") instead of a number.
        builder.Property(u => u.Provider)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(u => u.ExternalId)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasMaxLength(320);

        builder.Property(u => u.DisplayName)
            .HasMaxLength(User.MaxDisplayNameLength)
            .IsRequired();

        builder.Property(u => u.CreatedAtUtc)
            .IsRequired();

        // The same provider account can only ever have one row.
        builder.HasIndex(u => new { u.Provider, u.ExternalId })
            .IsUnique();

        // Domain events only live in memory and are never stored.
        builder.Ignore(u => u.DomainEvents);
    }
}