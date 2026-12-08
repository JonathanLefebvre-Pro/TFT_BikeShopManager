using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IRoleRepository"/> : only IsRoleExist is implemented.
/// </summary>
internal sealed class FakeRoleRepository(params int[] existingRoleIds) : IRoleRepository
{
    public Task<bool> IsRoleExist(int id, CancellationToken cancellationToken) =>
        Task.FromResult(existingRoleIds.Contains(id));

    public Task<IEnumerable<Role>> GetRoles(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<Role?> GetRoleById(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
