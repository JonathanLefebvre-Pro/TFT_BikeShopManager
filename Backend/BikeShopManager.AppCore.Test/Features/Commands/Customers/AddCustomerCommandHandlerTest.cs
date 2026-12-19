using BikeShopManager.AppCore.Features.Commands.Customers;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

public class AddCustomerCommandHandlerTest
{
    private const string VatNumber = "BE0123456789";

    // "Database" content : empty by default, replaced with Arrange(...) when a test needs rows
    private FakeUserRepository _userRepository = new();
    private FakeCustomerRepository _customerRepository = new();

    /// <summary>
    /// Checks that adding a customer for a user who is already a customer returns AlreadyExists without
    /// writing anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ExistingCustomerForSameUser_ShouldReturnAlreadyExists()
    {
        Arrange(users: [ExistingJean()], customers: [new Customer { Id = 1, UserId = 1 }]);

        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(CustomerError.AlreadyExists, result.Error);
        // Nothing reaches the database : the UQ_Customers_UserId violation is avoided
        Assert.Empty(_userRepository.CreatedUsers);
        Assert.Empty(_customerRepository.CreatedCustomers);
    }

    /// <summary>
    /// Checks that a disabled customer also blocks a new customer for the same user.
    /// </summary>
    [Fact]
    public async Task HandleAsync_DisabledCustomerForSameUser_ShouldReturnAlreadyExists()
    {
        Arrange(
            users: [ExistingJean()],
            customers: [new Customer { Id = 1, UserId = 1, IsActive = false }]
        );

        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(CustomerError.AlreadyExists, result.Error);
        Assert.Empty(_customerRepository.CreatedCustomers);
    }

    /// <summary>
    /// Checks that an email already used by another person returns the User AlreadyExists error without
    /// writing anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_EmailUsedByAnotherPerson_ShouldReturnUserAlreadyExists()
    {
        Arrange(users: [ExistingJean()], customers: []);

        var result = await CreateHandler()
            .HandleAsync(NewCommand(firstName: "Marie", lastName: "Durand"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UserError.AlreadyExists, result.Error);
        // Nothing reaches the database : the UX_Users_Email violation is avoided
        Assert.Empty(_userRepository.CreatedUsers);
        Assert.Empty(_customerRepository.CreatedCustomers);
    }

    /// <summary>
    /// Checks that an existing user who is not yet a customer is reused, and only the customer is created.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ExistingUserWithoutCustomer_ShouldReuseUserAndCreateCustomer()
    {
        // Ex : an employee (same identity) who becomes a customer
        Arrange(users: [ExistingJean()], customers: []);

        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        // The existing user is reused, no new user is inserted
        Assert.Empty(_userRepository.CreatedUsers);
        Customer created = Assert.Single(_customerRepository.CreatedCustomers);
        Assert.Equal(1, created.UserId);
        Assert.Equal(VatNumber, created.VatNumber);
        Assert.Equal(created.Id, result.Data);
    }

    /// <summary>
    /// Checks that a new person creates both the user and the customer, linked together.
    /// </summary>
    [Fact]
    public async Task HandleAsync_NewUser_ShouldCreateUserAndCustomer()
    {
        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        User createdUser = Assert.Single(_userRepository.CreatedUsers);
        Customer created = Assert.Single(_customerRepository.CreatedCustomers);
        Assert.Equal(createdUser.Id, created.UserId);
        Assert.Equal(created.Id, result.Data);
    }

    /// <summary>
    /// Replaces the fake repositories with ones that hold the given users and customers.
    /// </summary>
    private void Arrange(IEnumerable<ExistingUser> users, IEnumerable<Customer> customers)
    {
        _userRepository = new FakeUserRepository(users);
        _customerRepository = new FakeCustomerRepository(customers);
    }

    /// <summary>
    /// Creates the handler with the current fake repositories.
    /// </summary>
    private AddCustomerCommandHandler CreateHandler() => new(_customerRepository, _userRepository);

    /// <summary>
    /// Returns the user Jean Dupont, stored with id 1.
    /// </summary>
    private static ExistingUser ExistingJean() =>
        new()
        {
            Id = 1,
            FirstName = "Jean",
            LastName = "Dupont",
            Email = "jean@bikeshop.test",
        };

    /// <summary>
    /// Builds an add command for Jean's email, with the given first and last name.
    /// </summary>
    private static AddCustomerCommand NewCommand(
        string firstName = "Jean",
        string lastName = "Dupont"
    ) =>
        new(
            new Customer { VatNumber = VatNumber },
            new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = "jean@bikeshop.test",
            }
        );
}
