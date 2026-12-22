using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Queries;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Queries.Employees;

public class GetEmployeeByIdQueryHandler : IQueryHandlerAsync<GetEmployeeByIdQuery, Employee>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRoleRepository _employeeRoleRepository;
    private readonly IRoleRepository _roleRepository;

    public GetEmployeeByIdQueryHandler(
        IEmployeeRepository employeeRepository,
        IUserRepository userRepository,
        IEmployeeRoleRepository employeeRoleRepository,
        IRoleRepository roleRepository
    )
    {
        _employeeRepository = employeeRepository;
        _userRepository = userRepository;
        _employeeRoleRepository = employeeRoleRepository;
        _roleRepository = roleRepository;
    }

    public async Task<Result<Employee>> HandleAsync(
        GetEmployeeByIdQuery query,
        CancellationToken cancellationToken
    )
    {
        Employee? employee = await _employeeRepository.GetEmployeeById(query.Id, cancellationToken);

        if (employee is null)
            return Result<Employee>.Failure(EmployeeError.NotFound);

        User? user = await _userRepository.GetUserById(employee.UserId, cancellationToken);

        if (user is null)
            return Result<Employee>.Failure(UserError.NotFound);

        employee.UpdateUser(user);

        //Get employee role
        int roleId = await _employeeRoleRepository.GetEmployeeRole(employee.Id, cancellationToken);
        if (roleId is 0)
            return Result<Employee>.Failure(EmployeeRoleError.NotFound);

        Role? role = await _roleRepository.GetRoleById(roleId, cancellationToken);
        if (role is null)
            return Result<Employee>.Failure(RoleError.NotFound);

        employee.UpdateRole(role);

        return employee;
    }
}
