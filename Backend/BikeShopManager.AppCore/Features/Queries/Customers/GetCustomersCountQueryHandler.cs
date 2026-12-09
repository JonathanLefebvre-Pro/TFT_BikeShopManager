using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;

namespace BikeShopManager.AppCore.Features.Queries.Customers;

public class GetCustomersCountQueryHandler(ICustomerRepository CustomerRepository)
    : IQueryHandlerAsync<GetCustomersCountQuery, int>
{
    public async Task<Result<int>> HandleAsync(
        GetCustomersCountQuery query,
        CancellationToken cancellationToken
    )
    {
        int count = await CustomerRepository.GetCustomersCount(cancellationToken);
        return Result<int>.Success(count);
    }
}
