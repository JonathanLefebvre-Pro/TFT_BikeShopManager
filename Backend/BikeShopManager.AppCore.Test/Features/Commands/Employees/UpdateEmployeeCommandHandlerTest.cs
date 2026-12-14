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

    [Fact]
    public async Task HandleAsync_UnknownEmployee_ShouldReturnNotFound()
    {
        var result = await CreateHandler()
            .HandleAsync(NewCommand("jean@bikeshop.test", id: 99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(EmployeeError.NotFound, result.Error);
        AssertNothingUpdated();
    }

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

    private UpdateEmployeeCommandHandler CreateHandler() =>
        new(_employeeRepository, _userRepository, _employeeRoleRepository, _roleRepository);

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

    private void AssertNothingUpdated()
    {
        Assert.Empty(_userRepository.UpdatedUsers);
        Assert.Empty(_employeeRepository.UpdatedEmployeeIds);
        Assert.Empty(_employeeRoleRepository.UpdatedEmployeeRoles);
    }
}
