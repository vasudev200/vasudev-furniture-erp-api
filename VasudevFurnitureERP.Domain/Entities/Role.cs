namespace VasudevFurnitureERP.Domain.Entities;

public class Role
{
    public long Id { get; set; }

    // Admin, Employee
    public string Name { get; set; } = string.Empty;

    // Audit Fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? UpdatedBy { get; set; }
    
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    // Navigation Property
    public ICollection<User> Users { get; set; } = new List<User>();
}
