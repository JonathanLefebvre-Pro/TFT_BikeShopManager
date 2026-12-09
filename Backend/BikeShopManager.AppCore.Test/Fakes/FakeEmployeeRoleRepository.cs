using BikeShopManager.AppCore.Interfaces.Repositories;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IEmployeeRoleRepository"/> : only CreateEmployeeRole is implemented.
/// </summary>
internal sealed class FakeEmployeeRoleRepository : IEmployeeRoleRepository
{
    /// <summary>(EmployeeId, RoleId) pairs inserted through CreateEmployeeRole.</summary>
    public List<(int EmployeeId, int RoleId)> CreatedEmployeeRoles { get; } = [];

    public Task<bool> CreateEmployeeRole(
        int employeeId,
        int roleId,
        CancellationToken cancellationToken
    )
    {
        CreatedEmployeeRoles.Add((employeeId, roleId));
        return Task.FromResult(true);
    }

    public Task<int> GetEmployeeRole(int employeeId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<IEnumerable<int>> GetEmployeesByRole(
        int roleId,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<bool> UpdateEmployeeRole(
        int employeeId,
        int roleId,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
