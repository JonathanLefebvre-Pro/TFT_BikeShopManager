using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IEmployeeRepository"/>.
/// Only GetEmployeeByUserId and CreateEmployee are implemented : the other methods throw,
/// so an unexpected call makes the test fail loudly.
/// </summary>
internal sealed class FakeEmployeeRepository : IEmployeeRepository
{
    private readonly List<Employee> _employees;

    public FakeEmployeeRepository(IEnumerable<Employee>? employees = null)
    {
        _employees = employees?.ToList() ?? [];
    }

    /// <summary>Employees inserted through CreateEmployee.</summary>
    public List<Employee> CreatedEmployees { get; } = [];

    public Task<Employee?> GetEmployeeByUserId(int id, CancellationToken cancellationToken) =>
        Task.FromResult(
            _employees.Concat(CreatedEmployees).FirstOrDefault(employee => employee.UserId == id)
        );

    public Task<int> CreateEmployee(
        int userId,
        Employee employee,
        CancellationToken cancellationToken
    )
    {
        int id = _employees.Count + CreatedEmployees.Count + 1;
        employee.Id = id;
        employee.UserId = userId;
        CreatedEmployees.Add(employee);
        return Task.FromResult(id);
    }

    public Task<IEnumerable<Employee>> GetEmployees(
        int offset,
        int limit,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<Employee?> GetEmployeeById(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<int> GetEmployeeUserId(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<int> GetEmployeesCount(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<bool> DisableEmployee(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<bool> EnableEmployee(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<bool> UpdateEmployee(
        int id,
        Employee employee,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<bool> UpdateEmployeePassword(
        int id,
        string passwordHash,
        string securityStamp,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<bool> IsEmployeeExist(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<bool> UpdateEmployeeSecurityStamp(
        int id,
        string securityStamp,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
