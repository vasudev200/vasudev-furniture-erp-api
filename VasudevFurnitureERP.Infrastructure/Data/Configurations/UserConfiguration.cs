using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VasudevFurnitureERP.Domain.Entities;

namespace VasudevFurnitureERP.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Primary Key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(x => x.PhoneNumber)
               .IsRequired()
               .HasMaxLength(15);

        builder.Property(x => x.Password)
               .IsRequired()
                .HasColumnType("text");

        builder.Property(x => x.Address)
               .HasMaxLength(250);

        builder.Property(x => x.Gender)
               .HasMaxLength(10);

        builder.Property(x => x.ProfileImage)
                .HasColumnType("text");

        // Unique Constraints
        builder.HasIndex(x => x.Email)
               .IsUnique();

        builder.HasIndex(x => x.PhoneNumber)
               .IsUnique();

        // Default Values
        builder.Property(x => x.IsActive)
               .HasDefaultValue(true);

        builder.Property(x => x.IsDeleted)
               .HasDefaultValue(false);

        builder.Property(x => x.CreatedAt)
     .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationship
        builder.HasOne(x => x.Role)
               .WithMany(x => x.Users)
               .HasForeignKey(x => x.RoleId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
