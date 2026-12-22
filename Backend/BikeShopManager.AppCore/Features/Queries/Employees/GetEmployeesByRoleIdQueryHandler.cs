using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Queries.Employees;

public class GetEmployeesByRoleIdQueryHandler(
    IEmployeeRepository EmployeeRepository,
    IEmployeeRoleRepository EmployeeRoleRepository,
    IUserRepository UserRepository,
    IRoleRepository RoleRepository
) : IQueryHandlerAsync<GetEmployeesByRoleIdQuery, IEnumerable<Employee>>
{
    public async Task<Result<IEnumerable<Employee>>> HandleAsync(
        GetEmployeesByRoleIdQuery query,
        CancellationToken cancellationToken
    )
    {
        //Check if the role exist
        bool isRoleExist = await RoleRepository.IsRoleExist(query.Id, cancellationToken);
        if (!isRoleExist)
            return Result<IEnumerable<Employee>>.Failure(RoleError.NotFound);

        //Get all the employees from the Persons.EmployeeRoles that match the role id
        IEnumerable<int> employeeIds = await EmployeeRoleRepository.GetEmployeesByRole(
            query.Id,
            cancellationToken
        );

        if (employeeIds is null || employeeIds.Count() <= 0)
            return Result<IEnumerable<Employee>>.Failure(EmployeeError.NotFound);

        //reate a list of employees based on the list of ids
        List<Employee> employees = new List<Employee>();
        foreach (int id in employeeIds)
        {
            Employee? emp = await EmployeeRepository.GetEmployeeById(id, cancellationToken);
            if (emp is not null)
            {
                //Get employee user
                User? user = await UserRepository.GetUserById(emp.UserId, cancellationToken);
                if (user is null)
                    return Result<IEnumerable<Employee>>.Failure(UserError.NotFound);

                emp.UpdateUser(user);

                //Get employee role
                int roleId = await EmployeeRoleRepository.GetEmployeeRole(
                    emp.Id,
                    cancellationToken
                );
                if (roleId is 0)
                    return Result<IEnumerable<Employee>>.Failure(EmployeeRoleError.NotFound);

                Role? role = await RoleRepository.GetRoleById(roleId, cancellationToken);
                if (role is null)
                    return Result<IEnumerable<Employee>>.Failure(RoleError.NotFound);

                emp.UpdateRole(role);

                employees.Add(emp);
            }
        }

        if (employees is null || employees.Count() <= 0)
            return Result<IEnumerable<Employee>>.Failure(EmployeeError.NotFound);

        return Result<IEnumerable<Employee>>.Success(employees);
    }
}
