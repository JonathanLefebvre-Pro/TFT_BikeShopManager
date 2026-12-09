using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetEmployees(int offset, int limit, CancellationToken cancellationToken);
    Task<int> CreateEmployee(int userId, Employee employee, CancellationToken cancellationToken);
    Task<Employee?> GetEmployeeById(int id, CancellationToken cancellationToken);
    Task<Employee?> GetEmployeeByUserId(int id, CancellationToken cancellationToken);
    Task<int> GetEmployeeUserId(int id, CancellationToken cancellationToken);
    Task<int> GetEmployeesCount(CancellationToken cancellationToken);
    Task<bool> DisableEmployee(int id, CancellationToken cancellationToken);
    Task<bool> EnableEmployee(int id, CancellationToken cancellationToken);
    Task<bool> UpdateEmployee(int id, Employee employee, CancellationToken cancellationToken);
    Task<bool> UpdateEmployeePassword(int id, string passwordHash, string securityStamp, CancellationToken cancellationToken);
    Task<bool> IsEmployeeExist(int id, CancellationToken cancellationToken);
    Task<bool> UpdateEmployeeSecurityStamp(int id, string securityStamp, CancellationToken cancellationToken);
}
