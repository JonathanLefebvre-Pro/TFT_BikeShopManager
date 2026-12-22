using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.AppCore.Features.Results;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Features.Commands.Customers;

public class UpdateCustomerCommandHandler : ICommandHandlerAsync<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserRepository _userRepository;

    public UpdateCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IUserRepository userRepository
    )
    {
        _customerRepository = customerRepository;
        _userRepository = userRepository;
    }

    public async Task<Result> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        //Get the customer userId from the customer id
        int userId = await _customerRepository.GetCustomerUserId(command.Id, cancellationToken);

        if (userId is 0)
            return Result.Failure(CustomerError.NotFound);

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

        //Update the customer row
        try
        {
            bool isCustomerUpdated = await _customerRepository.UpdateCustomer(
                command.Id,
                command.Customer.VatNumber,
                cancellationToken
            );
            if (!isCustomerUpdated)
                return Result.Failure(CustomerError.NotUpdated);
        }
        catch (Exception ex)
        {
            return ex;
        }

        return Result.Success();
    }
}
