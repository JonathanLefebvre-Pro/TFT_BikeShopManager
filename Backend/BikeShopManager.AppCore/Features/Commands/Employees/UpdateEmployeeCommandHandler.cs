using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Commands.Employees;

public class UpdateEmployeeCommandHandler : ICommandHandlerAsync<UpdateEmployeeCommand>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRoleRepository _employeeRoleRepository;
    private readonly IRoleRepository _roleRepository;

    public UpdateEmployeeCommandHandler(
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

    public async Task<Result> HandleAsync(
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken
    )
    {
        //Check if the role to add exist in the role table
        bool isRoleExist = await _roleRepository.IsRoleExist(command.RoleId, cancellationToken);
        if (!isRoleExist)
            return Result.Failure(RoleError.NotFound);

        //Get the employee userId from the employee id
        int userId = await _employeeRepository.GetEmployeeUserId(command.Id, cancellationToken);

        if (userId is 0)
            return Result.Failure(EmployeeError.NotFound);

        //Check that the new email is not used by another user
        if (command.User.Contact.Email is not null)
        {
            ExistingUser? existingUser = await _userRepository.GetUserByMail(
                command.User.Contact.Email,
                cancellationToken
            );
            if (existingUser is not null && existingUser.Id != userId)
                return Result.Failure(UserError.AlreadyExists);
        }

        //Update the user row
        try
        {
            bool isUserUpdated = await _userRepository.UpdateUser(
                userId,
                command.User,
                cancellationToken
            );
            if (!isUserUpdated)
                return Result.Failure(UserError.NotUpdated);
        }
        catch (Exception ex)
        {
            return ex;
        }

        //Update the Employee row
        try
        {
            bool isEmployeeUpdated = await _employeeRepository.UpdateEmployee(
                command.Id,
                command.Employee,
                cancellationToken
            );
            if (!isEmployeeUpdated)
                return Result.Failure(EmployeeError.NotUpdated);
        }
        catch (Exception ex)
        {
            return ex;
        }

        //Update the role id
        try
        {
            bool isRoleUpdated = await _employeeRoleRepository.UpdateEmployeeRole(
                command.Id,
                command.RoleId,
                cancellationToken
            );
            if (!isRoleUpdated)
                return Result.Failure(RoleError.NotUpdated);
        }
        catch (Exception ex)
        {
            return ex;
        }

        return Result.Success();
    }
}
