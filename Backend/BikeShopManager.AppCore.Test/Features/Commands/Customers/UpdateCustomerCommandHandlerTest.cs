using BikeShopManager.AppCore.Features.Commands.Customers;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

public class UpdateCustomerCommandHandlerTest
{
    private const int CustomerId = 1;
    private const int UserId = 1;
    private const string VatNumber = "BE0123456789";

    // "Database" : Jean (user 1, customer 1) and Marie (user 2, not a customer)
    private readonly FakeUserRepository _userRepository = new(
        [
            new ExistingUser
            {
                Id = UserId,
                FirstName = "Jean",
                LastName = "Dupont",
                Email = "jean@bikeshop.test",
            },
            new ExistingUser
            {
                Id = 2,
                FirstName = "Marie",
                LastName = "Durand",
                Email = "marie@bikeshop.test",
            },
        ]
    );
    private readonly FakeCustomerRepository _customerRepository = new(
        [new Customer { Id = CustomerId, UserId = UserId }]
    );

    /// <summary>
    /// Checks that updating an unknown customer returns NotFound without updating anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_UnknownCustomer_ShouldReturnNotFound()
    {
        var result = await CreateHandler()
            .HandleAsync(NewCommand("jean@bikeshop.test", id: 99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(CustomerError.NotFound, result.Error);
        AssertNothingUpdated();
    }

    /// <summary>
    /// Checks that an email already used by another user returns the User AlreadyExists error without
    /// updating anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_EmailUsedByAnotherUser_ShouldReturnUserAlreadyExists()
    {
        var result = await CreateHandler()
            .HandleAsync(NewCommand("marie@bikeshop.test"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UserError.AlreadyExists, result.Error);
        // Nothing reaches the database : the UX_Users_Email violation is avoided
        AssertNothingUpdated();
    }

    /// <summary>
    /// Checks that the user and the customer are both updated when the email is free, unchanged or missing.
    /// </summary>
    [Theory]
    [InlineData("jean@bikeshop.test")] // Own email kept
    [InlineData("JEAN@bikeshop.test")] // Own email, other case
    [InlineData("jean.dupont@bikeshop.test")] // New free email
    [InlineData(null)] // No email (UX_Users_Email is filtered)
    public async Task HandleAsync_EmailNotUsedByAnotherUser_ShouldUpdateUserAndCustomer(
        string? email
    )
    {
        var result = await CreateHandler().HandleAsync(NewCommand(email), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(UserId, Assert.Single(_userRepository.UpdatedUsers).UserId);
        Assert.Equal((CustomerId, VatNumber), Assert.Single(_customerRepository.UpdatedCustomers));
    }

    /// <summary>
    /// Creates the handler with the fake repositories.
    /// </summary>
    private UpdateCustomerCommandHandler CreateHandler() =>
        new(_customerRepository, _userRepository);

    /// <summary>
    /// Builds an update command for Jean with the given email and customer id.
    /// </summary>
    private static UpdateCustomerCommand NewCommand(string? email, int id = CustomerId) =>
        new(
            id,
            new Customer { VatNumber = VatNumber },
            new User
            {
                FirstName = "Jean",
                LastName = "Dupont",
                Email = email,
            }
        );

    /// <summary>
    /// Checks that neither the user nor the customer was updated.
    /// </summary>
    private void AssertNothingUpdated()
    {
        Assert.Empty(_userRepository.UpdatedUsers);
        Assert.Empty(_customerRepository.UpdatedCustomers);
    }
}
