using System.Data;

namespace VasudevFurnitureERP.Domain.Entities;

public class User
{
    public long Id { get; set; }

    // Basic Info
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    // Profile Info
    public string? Address { get; set; }

    public string? Gender { get; set; }

    public string? ProfileImage { get; set; }

    // Role Relation
    public long RoleId { get; set; }

    public Role Role { get; set; }

    // Audit Fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? UpdatedBy { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

}