using BikeShopManager.AppCore.Features.Commands.Employees;
using BikeShopManager.AppCore.Features.Errors;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

public class UpdateEmployeeCommandHandlerTest
{
    private const int EmployeeId = 1;
    private const int UserId = 1;
    private const int SellerRoleId = 3;

    // "Database" : Jean (user 1, employee 1) and Marie (user 2, not an employee)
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
    private readonly FakeEmployeeRepository _employeeRepository = new(
        [new Employee { Id = EmployeeId, UserId = UserId }]
    );
    private readonly FakeRoleRepository _roleRepository = new(SellerRoleId);
    private readonly FakeEmployeeRoleRepository _employeeRoleRepository = new();

    /// <summary>
    /// Checks that an unknown role returns the Role NotFound error before any update.
    /// </summary>
    [Fact]
    public async Task HandleAsync_UnknownRole_ShouldReturnRoleNotFound()
    {
        var result = await CreateHandler()
            .HandleAsync(NewCommand("jean@bikeshop.test", roleId: 99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(RoleError.NotFound, result.Error);
        // The role is checked before any update
        AssertNothingUpdated();
    }

    /// <summary>
    /// Checks that updating an unknown employee returns NotFound without updating anything.
    /// </summary>
    [Fact]
    public async Task HandleAsync_UnknownEmployee_ShouldReturnNotFound()
    {
        var result = await CreateHandler()
            .HandleAsync(NewCommand("jean@bikeshop.test", id: 99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(EmployeeError.NotFound, result.Error);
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
    /// Checks that the user, the employee and its role are all updated when the email is free, unchanged or
    /// missing.
    /// </summary>
    [Theory]
    [InlineData("jean@bikeshop.test")] // Own email kept
    [InlineData("jean.dupont@bikeshop.test")] // New free email
    [InlineData(null)] // No email (UX_Users_Email is filtered)
    public async Task HandleAsync_EmailNotUsedByAnotherUser_ShouldUpdateUserEmployeeAndRole(
        string? email
    )
    {
        var result = await CreateHandler().HandleAsync(NewCommand(email), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(UserId, Assert.Single(_userRepository.UpdatedUsers).UserId);
        Assert.Equal(EmployeeId, Assert.Single(_employeeRepository.UpdatedEmployeeIds));
        Assert.Equal(
            (EmployeeId, SellerRoleId),
            Assert.Single(_employeeRoleRepository.UpdatedEmployeeRoles)
        );
    }

    /// <summary>
    /// Creates the handler with the fake repositories.
    /// </summary>
    private UpdateEmployeeCommandHandler CreateHandler() =>
        new(_employeeRepository, _userRepository, _employeeRoleRepository, _roleRepository);

    /// <summary>
    /// Builds an update command for Jean with the given email, employee id and role.
    /// </summary>
    private static UpdateEmployeeCommand NewCommand(
        string? email,
        int id = EmployeeId,
        int roleId = SellerRoleId
    ) =>
        new(
            id,
            new Employee { HiredAt = new DateOnly(2026, 1, 1) },
            new User
            {
                FirstName = "Jean",
                LastName = "Dupont",
                Email = email,
            },
            roleId
        );

    /// <summary>
    /// Checks that neither the user, the employee nor the role was updated.
    /// </summary>
    private void AssertNothingUpdated()
    {
        Assert.Empty(_userRepository.UpdatedUsers);
        Assert.Empty(_employeeRepository.UpdatedEmployeeIds);
        Assert.Empty(_employeeRoleRepository.UpdatedEmployeeRoles);
    }
}
