namespace BikeShopManager.Domain.Entities.Shared;

public interface IAudit
{
    DateTime CreatedAt { get; }
    DateTime UpdatedAt { get; }
}
