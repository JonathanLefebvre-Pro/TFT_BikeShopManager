namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IEmployeeRoleRepository
{
    Task<bool> CreateEmployeeRole(int employeeId, int roleId, CancellationToken cancellationToken);
    Task<int> GetEmployeeRole(int employeeId, CancellationToken cancellationToken);
    Task<IEnumerable<int>> GetEmployeesByRole(int roleId, CancellationToken cancellationToken);
    Task<bool> UpdateEmployeeRole(int employeeId, int roleId, CancellationToken cancellationToken);
}
