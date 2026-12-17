using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IRoleRepository"/> : only IsRoleExist is implemented.
/// </summary>
internal sealed class FakeRoleRepository(params int[] existingRoleIds) : IRoleRepository
{
    /// <summary>
    /// Returns true when the id is one of the role ids given at creation.
    /// </summary>
    public Task<bool> IsRoleExist(int id, CancellationToken cancellationToken) =>
        Task.FromResult(existingRoleIds.Contains(id));

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<IEnumerable<Role>> GetRoles(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<Role?> GetRoleById(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
