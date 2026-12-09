using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetCustomers(int offset, int limit, CancellationToken cancellationToken);
    Task<int> CreateCustomer(int userId, string? vatNumber, CancellationToken cancellationToken);
    Task<Customer?> GetCustomerById(int id, CancellationToken cancellationToken);
    Task<Customer?> GetCustomerByUserId(int id, CancellationToken cancellationToken);
    Task<int> GetCustomerUserId(int id, CancellationToken cancellationToken);
    Task<int> GetCustomersCount(CancellationToken cancellationToken);
    Task<bool> DisableCustomer(int id, CancellationToken cancellationToken);
    Task<bool> EnableCustomer(int id, CancellationToken cancellationToken);
    Task<bool> UpdateCustomer(int id, string? vatNumber, CancellationToken cancellationToken);
    Task<bool> IsCustomerExist(int id, CancellationToken cancellationToken);
}
