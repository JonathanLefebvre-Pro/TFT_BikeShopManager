namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IStockActivableRepository<T>
{
    Task<bool> Disable(int id, CancellationToken cancellationToken);
    Task<bool> Enable(int id, CancellationToken cancellationToken);
}
