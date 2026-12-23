using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.Entities;

public sealed class Customer : Entity, IAudit
{
    private Customer(int id, int userId, string? vatNumber)
        : base(id)
    {
        UserId = userId;
        VatNumber = vatNumber;
    }

    public int UserId { get; private set; }
    public string? VatNumber { get; private set; }
    public bool IsActive { get; private set; }

    public User User { get; private set; } = default!;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static Customer Create(string? vatNumber)
    {
        //TODO : Validate inputs
        Customer customer = new Customer(0, 0, vatNumber);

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
