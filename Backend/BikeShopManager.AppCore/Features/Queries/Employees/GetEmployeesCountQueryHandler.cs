using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;

namespace BikeShopManager.AppCore.Features.Queries.Employees;

public class GetEmployeesCountQueryHandler(IEmployeeRepository EmployeeRepository)
    : IQueryHandlerAsync<GetEmployeesCountQuery, int>
{
    public async Task<Result<int>> HandleAsync(
        GetEmployeesCountQuery query,
        CancellationToken cancellationToken
    )
    {
        int count = await EmployeeRepository.GetEmployeesCount(cancellationToken);
        return Result<int>.Success(count);
    }
}
