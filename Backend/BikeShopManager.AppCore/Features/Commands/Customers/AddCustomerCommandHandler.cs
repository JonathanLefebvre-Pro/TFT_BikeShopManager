using BikeShopManager.AppCore.Extensions;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Commands.Customers;

public class AddCustomerCommandHandler : ICommandHandlerAsync<AddCustomerCommand, int>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserRepository _userRepository;

    public AddCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IUserRepository userRepository
    )
    {
        _customerRepository = customerRepository;
        _userRepository = userRepository;
    }

    public async Task<Result<int>> HandleAsync(
        AddCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        //Check if a user already uses this email
        //If yes -> compare its identity with the one inputed by the user
        //  same identity      -> reuse the existing user (unless already a customer)
        //  different identity -> the email belongs to someone else : conflict
        //If not -> create a new user
        ExistingUser? existingUser = await _userRepository.GetUserByMail(
            command.User.Contact.Email!,
            cancellationToken
        );

        int userRowId;
        if (existingUser is not null)
        {
            //Check if fields (email, FirstName, LastName and Birthdate) are the same between the existing user and the new one
            if (!UsersExtension.IsSameIdentity(existingUser, command.User))
                return Result<int>.Failure(UserError.AlreadyExists);

            userRowId = existingUser.Id;
            Customer? customer = await _customerRepository.GetCustomerByUserId(
                userRowId,
                cancellationToken
            );
            //If customer already exists, return failure to avoid UNIQUE constraint error
            if (customer is not null)
                return Result<int>.Failure(CustomerError.AlreadyExists);
        }
        else
        {
            //Insert user data in User table and recover row id
            try
            {
                //Unexpected SQL failure (or two simultaneous inserts with the same email)
                userRowId = await _userRepository.CreateUser(command.User, cancellationToken);
                if (userRowId is 0)
                    return Result<int>.Failure(UserError.NotInserted);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        //Insert Customer data in Customer table and recover row id
        int customerRowId;
        try
        {
            customerRowId = await _customerRepository.CreateCustomer(
                userRowId,
                command.Customer.VatNumber,
                cancellationToken
            );
            if (customerRowId is 0)
                return Result<int>.Failure(CustomerError.NotInserted);
        }
        catch (Exception ex)
        {
            return ex;
        }

        return Result<int>.Success(customerRowId);
    }
}
