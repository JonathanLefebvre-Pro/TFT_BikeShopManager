using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetRoles(CancellationToken cancellationToken);

    Task<Role?> GetRoleById(int id, CancellationToken cancellationToken);

    Task<bool> IsRoleExist(int id, CancellationToken cancellationToken);
}
