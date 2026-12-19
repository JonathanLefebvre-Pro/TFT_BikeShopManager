using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IEmployeeRepository"/>.
/// Only GetEmployeeByUserId, GetEmployeeUserId, CreateEmployee and UpdateEmployee are implemented : the other methods throw,
/// so an unexpected call makes the test fail loudly.
/// </summary>
internal sealed class FakeEmployeeRepository : IEmployeeRepository
{
    private readonly List<Employee> _employees;

    /// <summary>
    /// Creates the fake with the given employees already "in the database".
    /// </summary>
    public FakeEmployeeRepository(IEnumerable<Employee>? employees = null)
    {
        _employees = employees?.ToList() ?? [];
    }

    /// <summary>Employees inserted through CreateEmployee.</summary>
    public List<Employee> CreatedEmployees { get; } = [];

    /// <summary>
    /// Returns the employee linked to the given user id, among the existing and created ones, or null.
    /// </summary>
    public Task<Employee?> GetEmployeeByUserId(int id, CancellationToken cancellationToken) =>
        Task.FromResult(
            _employees.Concat(CreatedEmployees).FirstOrDefault(employee => employee.UserId == id)
        );

    /// <summary>
    /// Sets the next free id and the user id on the employee, records it and returns that id.
    /// </summary>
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

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<IEnumerable<Employee>> GetEmployees(
        int offset,
        int limit,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<Employee?> GetEmployeeById(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>0 when the employee does not exist, like the real repository.</summary>
    public Task<int> GetEmployeeUserId(int id, CancellationToken cancellationToken) =>
        Task.FromResult(
            _employees.Concat(CreatedEmployees).FirstOrDefault(employee => employee.Id == id)?.UserId
                ?? 0
        );

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<int> GetEmployeesCount(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> DisableEmployee(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> EnableEmployee(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>Employee ids updated through UpdateEmployee.</summary>
    public List<int> UpdatedEmployeeIds { get; } = [];

    /// <summary>
    /// Records the updated id and always reports the update as done.
    /// </summary>
    public Task<bool> UpdateEmployee(
        int id,
        Employee employee,
        CancellationToken cancellationToken
    )
    {
        UpdatedEmployeeIds.Add(id);
        return Task.FromResult(true);
    }

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> UpdateEmployeePassword(
        int id,
        string passwordHash,
        string securityStamp,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> IsEmployeeExist(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> UpdateEmployeeSecurityStamp(
        int id,
        string securityStamp,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
