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

    private void Arrange(IEnumerable<ExistingUser> users, IEnumerable<Customer> customers)
    {
        _userRepository = new FakeUserRepository(users);
        _customerRepository = new FakeCustomerRepository(customers);
    }

    private AddCustomerCommandHandler CreateHandler() => new(_customerRepository, _userRepository);

    private static ExistingUser ExistingJean() =>
        new()
        {
            Id = 1,
            FirstName = "Jean",
            LastName = "Dupont",
            Email = "jean@bikeshop.test",
        };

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
