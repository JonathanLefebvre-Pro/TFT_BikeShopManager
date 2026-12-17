using BikeShopManager.AppCore.Interfaces.Repositories;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IEmployeeRoleRepository"/> : only CreateEmployeeRole and UpdateEmployeeRole are implemented.
/// </summary>
internal sealed class FakeEmployeeRoleRepository : IEmployeeRoleRepository
{
    /// <summary>(EmployeeId, RoleId) pairs inserted through CreateEmployeeRole.</summary>
    public List<(int EmployeeId, int RoleId)> CreatedEmployeeRoles { get; } = [];

    /// <summary>
    /// Records the (employee, role) pair and always reports the insert as done.
    /// </summary>
    public Task<bool> CreateEmployeeRole(
        int employeeId,
        int roleId,
        CancellationToken cancellationToken
    )
    {
        CreatedEmployeeRoles.Add((employeeId, roleId));
        return Task.FromResult(true);
    }

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<int> GetEmployeeRole(int employeeId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<IEnumerable<int>> GetEmployeesByRole(
        int roleId,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    /// <summary>(EmployeeId, RoleId) pairs updated through UpdateEmployeeRole.</summary>
    public List<(int EmployeeId, int RoleId)> UpdatedEmployeeRoles { get; } = [];

    /// <summary>
    /// Records the (employee, role) pair and always reports the update as done.
    /// </summary>
    public Task<bool> UpdateEmployeeRole(
        int employeeId,
        int roleId,
        CancellationToken cancellationToken
    )
    {
        UpdatedEmployeeRoles.Add((employeeId, roleId));
        return Task.FromResult(true);
    }
}
