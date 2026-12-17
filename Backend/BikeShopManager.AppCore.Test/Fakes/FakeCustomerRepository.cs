using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="ICustomerRepository"/>.
/// Only GetCustomerByUserId, GetCustomerUserId, CreateCustomer and UpdateCustomer are implemented :
/// the other methods throw, so an unexpected call makes the test fail loudly.
/// </summary>
internal sealed class FakeCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;

    /// <summary>
    /// Creates the fake with the given customers already "in the database".
    /// </summary>
    public FakeCustomerRepository(IEnumerable<Customer>? customers = null)
    {
        _customers = customers?.ToList() ?? [];
    }

    /// <summary>Customers inserted through CreateCustomer.</summary>
    public List<Customer> CreatedCustomers { get; } = [];

    /// <summary>(CustomerId, VatNumber) pairs updated through UpdateCustomer.</summary>
    public List<(int CustomerId, string? VatNumber)> UpdatedCustomers { get; } = [];

    /// <summary>
    /// Customers given at creation, followed by those inserted since.
    /// </summary>
    private IEnumerable<Customer> AllCustomers => _customers.Concat(CreatedCustomers);

    /// <summary>
    /// Returns the customer linked to the given user id, or null.
    /// </summary>
    public Task<Customer?> GetCustomerByUserId(int id, CancellationToken cancellationToken) =>
        Task.FromResult(AllCustomers.FirstOrDefault(customer => customer.UserId == id));

    /// <summary>0 when the customer does not exist, like the real repository.</summary>
    public Task<int> GetCustomerUserId(int id, CancellationToken cancellationToken) =>
        Task.FromResult(AllCustomers.FirstOrDefault(customer => customer.Id == id)?.UserId ?? 0);

    /// <summary>
    /// Records a new active customer with the next free id, and returns that id.
    /// </summary>
    public Task<int> CreateCustomer(
        int userId,
        string? vatNumber,
        CancellationToken cancellationToken
    )
    {
        int id = _customers.Count + CreatedCustomers.Count + 1;
        CreatedCustomers.Add(
            new Customer
            {
                Id = id,
                UserId = userId,
                VatNumber = vatNumber,
                IsActive = true,
            }
        );
        return Task.FromResult(id);
    }

    /// <summary>
    /// Records the update and always reports it as done.
    /// </summary>
    public Task<bool> UpdateCustomer(
        int id,
        string? vatNumber,
        CancellationToken cancellationToken
    )
    {
        UpdatedCustomers.Add((id, vatNumber));
        return Task.FromResult(true);
    }

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<IEnumerable<Customer>> GetCustomers(
        int offset,
        int limit,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<Customer?> GetCustomerById(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<int> GetCustomersCount(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> DisableCustomer(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> EnableCustomer(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Not used by the tests : throws <see cref="NotImplementedException"/>.
    /// </summary>
    public Task<bool> IsCustomerExist(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
