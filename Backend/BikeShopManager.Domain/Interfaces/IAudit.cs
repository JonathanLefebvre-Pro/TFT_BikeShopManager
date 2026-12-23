namespace BikeShopManager.Domain.Interfaces;

public interface IAudit
{
    DateTime CreatedAt { get; }
    DateTime UpdatedAt { get; }
}
