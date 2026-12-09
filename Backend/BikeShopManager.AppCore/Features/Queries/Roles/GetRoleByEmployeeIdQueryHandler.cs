using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Features.Queries.Roles;

public class GetRoleByEmployeeIdQueryHandler(
    IEmployeeRepository EmployeeRepository,
    IEmployeeRoleRepository EmployeeRoleRepository,
    IRoleRepository RoleRepository
) : IQueryHandlerAsync<GetRoleByEmployeeIdQuery, Role>
{
    public async Task<Result<Role>> HandleAsync(
        GetRoleByEmployeeIdQuery query,
        CancellationToken cancellationToken
    )
    {
        //Check if employee exist
        bool isEmployeeExist = await EmployeeRepository.IsEmployeeExist(query.Id, cancellationToken);
        if (!isEmployeeExist)
            return Result<Role>.Failure(EmployeeError.NotFound);

        //Get roleId from the Persons.EmployeeRole table
        int roleId = await EmployeeRoleRepository.GetEmployeeRole(query.Id, cancellationToken);
        if (roleId is 0)
            Result<Role>.Failure(RoleError.NotFound);

        //Get the role from the Persons.Role table
        Role? role = await RoleRepository.GetRoleById(roleId, cancellationToken);

        return role is not null
            ? Result<Role>.Success(role)
            : Result<Role>.Failure(RoleError.NotFound);
    }
}
