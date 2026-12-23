using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.Entities;

public sealed class Role : Entity, IAudit
{
    private Role(int id, string name, string normalizedName)
        : base(id)
    {
        Name = name;
        NormalizedName = normalizedName;
    }

    public string Name { get; private set; }
    public string NormalizedName { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static Role Create(string name, string normalizedName)
    {
        //TODO : Validate inputs
        Role role = new Role(0, name, normalizedName);

        //TODO : Raise domain event

        return role;
    }

    public void Update(string name, string normalizedName)
    {
        Name = name;
        NormalizedName = normalizedName;
        UpdatedAt = DateTime.UtcNow;
    }
}
