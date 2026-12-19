using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Mappers;

namespace BikeShopManager.WebApi.Test;

public class EmployeeDtoMapperTest
{
    // Not Persons.Users fields : they go to the Employee entity, RoleId is sent apart by the controller
    private static readonly string[] NotUserFields =
    [
        "Password",
        "HiredAt",
        "ContractEndAt",
        "RoleId",
    ];

    /// <summary>
    /// Builds a valid <c>EmployeeAddDto</c> with every optional field filled, so that no property is left
    /// unchecked.
    /// </summary>
    private static EmployeeAddDto FullAddDto() =>
        EmployeeAddDtoFactory.Valid(d =>
        {
            d.ContractEndAt = new DateOnly(2026, 12, 31);
            d.Address = "Rue de la Gare 12";
            d.City = "Namur";
            d.ZipCode = "5000";
            d.Country = "Belgique";
            d.BirthDate = new DateOnly(1990, 3, 8);
        });

    /// <summary>
    /// Builds a valid <c>EmployeeUpdateDto</c> with every optional field filled, so that no property is left
    /// unchecked.
    /// </summary>
    private static EmployeeUpdateDto FullUpdateDto() =>
        EmployeeUpdateDtoFactory.Valid(d =>
        {
            d.ContractEndAt = new DateOnly(2026, 12, 31);
            d.Address = "Rue de la Gare 12";
            d.City = "Namur";
            d.ZipCode = "5000";
            d.Country = "Belgique";
            d.BirthDate = new DateOnly(1990, 3, 8);
        });

    /// <summary>
    /// Checks that the add DTO copies every identity field into the User entity, leaving out the employee
    /// fields and the role.
    /// </summary>
    [Fact]
    public void AddDto_ToUserEntity_ShouldCopyEveryUserField()
    {
        var dto = FullAddDto();

        MappingAssert.DtoCopiedToEntity(dto, dto.ToUserEntity(), ignored: NotUserFields);
    }

    /// <summary>
    /// Checks that the add DTO copies the password and the contract dates into the Employee entity.
    /// </summary>
    [Fact]
    public void AddDto_ToEmployeeEntity_ShouldCopyPasswordAndContract()
    {
        var dto = FullAddDto();

        var employee = dto.ToEmployeeEntity();

        Assert.Equal(dto.Password, employee.Password);
        Assert.Equal(dto.HiredAt, employee.HiredAt);
        Assert.Equal(dto.ContractEndAt, employee.ContractEndAt);
    }

    /// <summary>
    /// Checks that the update DTO copies every identity field into the User entity, leaving out the employee
    /// fields and the role.
    /// </summary>
    [Fact]
    public void UpdateDto_ToUserEntity_ShouldCopyEveryUserField()
    {
        var dto = FullUpdateDto();

        MappingAssert.DtoCopiedToEntity(dto, dto.ToUserEntity(), ignored: NotUserFields);
    }

    /// <summary>
    /// Checks that the update DTO copies the contract dates into the Employee entity.
    /// </summary>
    [Fact]
    public void UpdateDto_ToEmployeeEntity_ShouldCopyContract()
    {
        var dto = FullUpdateDto();

        var employee = dto.ToEmployeeEntity();

        Assert.Equal(dto.HiredAt, employee.HiredAt);
        Assert.Equal(dto.ContractEndAt, employee.ContractEndAt);
    }

    /// <summary>
    /// Checks that the User built from an employee DTO never allows marketing, for both add and update.
    /// </summary>
    [Fact]
    public void ToUserEntity_ShouldNeverAllowMarketing()
    {
        // Employees are not marketing targets : the flag is forced to false
        Assert.False(FullAddDto().ToUserEntity().AllowMarketing);
        Assert.False(FullUpdateDto().ToUserEntity().AllowMarketing);
    }

    /// <summary>
    /// Checks that a missing contract end date stays null in the Employee entity.
    /// </summary>
    [Fact]
    public void AddDto_WithoutContractEnd_ShouldKeepContractEndNull()
    {
        var dto = EmployeeAddDtoFactory.Valid(d => d.ContractEndAt = null);

        Assert.Null(dto.ToEmployeeEntity().ContractEndAt);
    }

    /// <summary>
    /// Checks that the response DTO combines the employee fields, the identity fields of its User and the
    /// fields of its Role.
    /// </summary>
    [Fact]
    public void ToEmployeeResponseDto_ShouldCopyEmployeeUserAndRoleFields()
    {
        var employee = new Employee
        {
            Id = 7,
            UserId = 12,
            HiredAt = new DateOnly(2024, 1, 15),
            ContractEndAt = new DateOnly(2026, 12, 31),
            IsActive = true,
            User = new User
            {
                Id = 12,
                FirstName = "Marie",
                LastName = "Lambert",
                Email = "marie.lambert@example.com",
                PhoneNumber = "0475 12 34 56",
                Address = "Rue de la Gare 12",
                City = "Namur",
                ZipCode = "5000",
                Country = "Belgique",
                BirthDate = new DateOnly(1990, 3, 8),
            },
            Role = new Role
            {
                Id = 3,
                Name = "Manager",
                NormalizedName = "MANAGER",
            },
        };

        var dto = employee.ToEmployeeResponseDto();

        Assert.Equal(7, dto.EmployeeId);
        Assert.Equal(employee.HiredAt, dto.HiredAt);
        Assert.Equal(employee.ContractEndAt, dto.ContractEndAt);
        Assert.True(dto.IsActive);
        Assert.Equal(3, dto.RoleId);
        Assert.Equal("Manager", dto.RoleName);
        Assert.Equal("MANAGER", dto.NormalizedRoleName);
        MappingAssert.EntityCopiedToDto(
            employee.User,
            dto,
            ignored:
            [
                "EmployeeId",
                "HiredAt",
                "ContractEndAt",
                "IsActive",
                "RoleId",
                "RoleName",
                "NormalizedRoleName",
            ]
        );
    }

    /// <summary>
    /// Checks that <c>EmployeeResponseDto</c> has no Password or PasswordHash property, so the password can
    /// never be returned.
    /// </summary>
    [Fact]
    public void ToEmployeeResponseDto_ShouldNotExposeThePassword()
    {
        Assert.Null(typeof(EmployeeResponseDto).GetProperty("Password"));
        Assert.Null(typeof(EmployeeResponseDto).GetProperty("PasswordHash"));
    }

    /// <summary>
    /// Checks that mapping a list of employees keeps the number of items and their order.
    /// </summary>
    [Fact]
    public void ToIEnumerableEmployeeResponseDtos_ShouldKeepCountAndOrder()
    {
        var employees = new[] { 3, 1, 2 }.Select(id => new Employee
        {
            Id = id,
            User = new User { FirstName = "Marie", LastName = "Lambert" },
            Role = new Role { Name = "Seller", NormalizedName = "SELLER" },
        });

        var dtos = employees.ToEmployeeResponseDtos();

        Assert.Equal([3, 1, 2], dtos.Select(dto => dto.EmployeeId));
    }
}
