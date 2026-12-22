using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Queries.Customers;

public class GetCustomerByIdQueryHandler : IQueryHandlerAsync<GetCustomerByIdQuery, Customer>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserRepository _userRepository;

    public GetCustomerByIdQueryHandler(
        ICustomerRepository customerRepository,
        IUserRepository userRepository
    )
    {
        _customerRepository = customerRepository;
        _userRepository = userRepository;
    }

    public async Task<Result<Customer>> HandleAsync(
        GetCustomerByIdQuery query,
        CancellationToken cancellationToken
    )
    {
        Customer? customer = await _customerRepository.GetCustomerById(query.Id, cancellationToken);

        if (customer is null)
            return Result<Customer>.Failure(CustomerError.NotFound);

        User? user = await _userRepository.GetUserById(customer.UserId, cancellationToken);

        if (user is null)
            return Result<Customer>.Failure(UserError.NotFound);

        customer.UpdateUser(user);
        return customer;
    }
}
