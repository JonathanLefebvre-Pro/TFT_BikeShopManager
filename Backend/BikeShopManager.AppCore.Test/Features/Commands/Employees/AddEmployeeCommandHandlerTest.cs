using BikeShopManager.AppCore.Features.Commands.Employees;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

public class AddEmployeeCommandHandlerTest
{
    private const int AdminRoleId = 1;
    private const string Password = "Password123!";

    // "Database" content : empty by default, replaced with Arrange(...) when a test needs rows
    private FakeUserRepository _userRepository = new();
    private FakeEmployeeRepository _employeeRepository = new();
    private readonly FakeRoleRepository _roleRepository = new(AdminRoleId);
    private readonly FakeEmployeeRoleRepository _employeeRoleRepository = new();

    /// <summary>
    /// Checks that adding an employee for a user who is already an employee returns AlreadyExists without
    /// writing anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ExistingEmployeeForSameUser_ShouldReturnAlreadyExists()
    {
        Arrange(users: [ExistingAdmin()], employees: [new Employee { Id = 1, UserId = 1 }]);

        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(EmployeeError.AlreadyExists, result.Error);
        // Nothing reaches the database : the UQ_Employees_UserId violation is avoided
        Assert.Empty(_userRepository.CreatedUsers);
        Assert.Empty(_employeeRepository.CreatedEmployees);
        Assert.Empty(_employeeRoleRepository.CreatedEmployeeRoles);
    }

    /// <summary>
    /// Checks that an email already used by another person returns the User AlreadyExists error without
    /// writing anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_EmailUsedByAnotherPerson_ShouldReturnUserAlreadyExists()
    {
        Arrange(
            users:
            [
                new ExistingUser
                {
                    Id = 1,
                    FirstName = "Marie",
                    LastName = "Durand",
                    Email = "admin@bikeshop.test",
                },
            ],
            employees: []
        );

        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UserError.AlreadyExists, result.Error);
        // Nothing reaches the database : the UX_Users_Email violation is avoided
        Assert.Empty(_userRepository.CreatedUsers);
        Assert.Empty(_employeeRepository.CreatedEmployees);
        Assert.Empty(_employeeRoleRepository.CreatedEmployeeRoles);
    }

    /// <summary>
    /// Checks that an existing user who is not yet an employee is reused, and the employee and its role are
    /// created.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ExistingUserWithoutEmployee_ShouldCreateEmployee()
    {
        // Ex : a customer (same identity) who becomes an employee
        Arrange(users: [ExistingAdmin()], employees: []);

        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        // The existing user is reused, no new user is inserted
        Assert.Empty(_userRepository.CreatedUsers);
        Employee created = Assert.Single(_employeeRepository.CreatedEmployees);
        Assert.Equal(1, created.UserId);
        Assert.Equal(created.Id, result.Data);
        AssertPasswordHashedAndStampSet(created);
        Assert.Equal(
            (created.Id, AdminRoleId),
            Assert.Single(_employeeRoleRepository.CreatedEmployeeRoles)
        );
    }

    /// <summary>
    /// Checks that a new person creates the user, the employee and its role, linked together.
    /// </summary>
    [Fact]
    public async Task HandleAsync_NewUser_ShouldCreateUserAndEmployee()
    {
        var result = await CreateHandler().HandleAsync(NewCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        User createdUser = Assert.Single(_userRepository.CreatedUsers);
        Employee created = Assert.Single(_employeeRepository.CreatedEmployees);
        Assert.Equal(createdUser.Id, created.UserId);
        Assert.Equal(created.Id, result.Data);
        AssertPasswordHashedAndStampSet(created);
        Assert.Equal(
            (created.Id, AdminRoleId),
            Assert.Single(_employeeRoleRepository.CreatedEmployeeRoles)
        );
    }

    /// <summary>
    /// Checks that an unknown role returns the Role NotFound error before the employee is created.
    /// </summary>
    [Fact]
    public async Task HandleAsync_UnknownRole_ShouldReturnRoleNotFound()
    {
        var result = await CreateHandler()
            .HandleAsync(NewCommand(roleId: 99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(RoleError.NotFound, result.Error);
        // The role is checked before the employee is inserted
        Assert.Empty(_employeeRepository.CreatedEmployees);
        Assert.Empty(_employeeRoleRepository.CreatedEmployeeRoles);
    }

    /// <summary>
    /// Replaces the fake repositories with ones that hold the given users and employees.
    /// </summary>
    private void Arrange(IEnumerable<ExistingUser> users, IEnumerable<Employee> employees)
    {
        _userRepository = new FakeUserRepository(users);
        _employeeRepository = new FakeEmployeeRepository(employees);
    }

    /// <summary>
    /// Creates the handler with the current fake repositories.
    /// </summary>
    private AddEmployeeCommandHandler CreateHandler() =>
        new(_employeeRepository, _userRepository, _employeeRoleRepository, _roleRepository);

    /// <summary>
    /// Returns the user Admin BikeShop, stored with id 1.
    /// </summary>
    private static ExistingUser ExistingAdmin() =>
        new()
        {
            Id = 1,
            FirstName = "Admin",
            LastName = "BikeShop",
            Email = "admin@bikeshop.test",
        };

    /// <summary>
    /// Builds an add command for the admin user with the given role.
    /// </summary>
    private static AddEmployeeCommand NewCommand(int roleId = AdminRoleId) =>
        new(
            new Employee
            {
                Password = Password,
                HiredAt = new DateOnly(2026, 1, 1),
                IsActive = true,
            },
            new User
            {
                FirstName = "Admin",
                LastName = "BikeShop",
                Email = "admin@bikeshop.test",
            },
            roleId
        );

    /// <summary>
    /// Checks that the password was hashed (not stored as is) and that a security stamp was set.
    /// </summary>
    private static void AssertPasswordHashedAndStampSet(Employee employee)
    {
        Assert.False(string.IsNullOrWhiteSpace(employee.PasswordHash));
        Assert.NotEqual(Password, employee.PasswordHash);
        Assert.False(string.IsNullOrWhiteSpace(employee.SecurityStamp));
    }
}
