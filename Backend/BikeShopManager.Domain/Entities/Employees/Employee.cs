using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.Entities;

public sealed class Employee : Entity, IAudit
{
    private Employee(int id, int userId, DateOnly hiredAt, DateOnly? contractEndAt)
        : base(id)
    {
        UserId = userId;
        HiredAt = hiredAt;
        ContractEndAt = contractEndAt;
    }

    public int UserId { get; private set; }
    public string Password { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string SecurityStamp { get; private set; } = default!;
    public int AccessFailedCount { get; private set; }
    public DateTimeOffset? LockoutEnd { get; private set; }
    public DateOnly HiredAt { get; private set; }
    public DateOnly? ContractEndAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    public User User { get; private set; } = default!;
    public Role Role { get; private set; } = default!;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static Employee Create(DateOnly hiredAt, DateOnly? contractEndAt)
    {
        //TODO : Validate inputs
        Employee employee = new Employee(0, 0, hiredAt, contractEndAt);

        //TODO : Raise domain event

        return employee;
    }

    public void Update(int userId, DateOnly hiredAt, DateOnly? contractEndAt)
    {
        UserId = userId;
        HiredAt = hiredAt;
        ContractEndAt = contractEndAt;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = PasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSecurityStamp(string securityStamp)
    {
        SecurityStamp = securityStamp;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUser(User user)
    {
        User = user;
    }

    public void UpdateRole(Role role)
    {
        Role = role;
    }

#warning //TODO : Remove password from entity
    public void UpdatePassword(string password)
    {
        Password = password;
    }
}
