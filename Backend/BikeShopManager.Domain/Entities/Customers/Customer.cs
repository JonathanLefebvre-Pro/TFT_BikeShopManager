using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.Domain.Entities;

public sealed class Customer : Entity, IAudit
{
    public Customer(int id, int userId, string? vatNumber, bool isActive)
        : base(id)
    {
        UserId = userId;
        VatNumber = vatNumber;
        IsActive = isActive;
    }

    public int UserId { get; private set; }
    public string? VatNumber { get; private set; }
    public bool IsActive { get; private set; }

    public User User { get; private set; } = default!;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static Customer Create(int id, int userId, string? vatNumber, bool isActive)
    {
        //TODO : Validate inputs
        Customer customer = new Customer(id, userId, vatNumber, isActive);

        //TODO : Raise domain event

        return customer;
    }

    public void Update(int userId, string? vatNumber)
    {
        UserId = userId;
        VatNumber = vatNumber;

        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUser(User user)
    {
        User = user;
    }
}
