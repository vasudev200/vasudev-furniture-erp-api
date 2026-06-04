using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VasudevFurnitureERP.Domain.Entities;

namespace VasudevFurnitureERP.Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // Primary Key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(10);

        // Default Values
        builder.Property(x => x.IsActive)
               .HasDefaultValue(true);

        builder.Property(x => x.IsDeleted)
               .HasDefaultValue(false);

        builder.Property(x => x.CreatedAt)
      .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationship
        builder.HasMany(x => x.Users)
               .WithOne(x => x.Role)
               .HasForeignKey(x => x.RoleId)
               .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(
    new Role
    {
        Id = 1,
        Name = "Admin",

        CreatedAt = new DateTime(2026, 5, 26, 0, 0, 0, DateTimeKind.Utc),
        CreatedBy = 1,

        IsActive = true,
        IsDeleted = false
    },

    new Role
    {
        Id = 2,
        Name = "Staff",

        CreatedAt = new DateTime(2026, 5, 26, 0, 0, 0, DateTimeKind.Utc),
        CreatedBy = 1,

        IsActive = true,
        IsDeleted = false
    }
);
    }
}
