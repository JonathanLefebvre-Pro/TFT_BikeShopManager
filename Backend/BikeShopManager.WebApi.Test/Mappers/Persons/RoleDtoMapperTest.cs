using BikeShopManager.Domain.Entities;
using BikeShopManager.WebApi.Mappers;

namespace BikeShopManager.WebApi.Test;

public class RoleDtoMapperTest
{
    /// <summary>
    /// Checks that <c>ToRoleResponseDto</c> copies every property of the role into the DTO.
    /// </summary>
    [Fact]
    public void ToRoleResponseDto_ShouldCopyEveryProperty()
    {
        var role = new Role
        {
            Id = 3,
            Name = "Manager",
            NormalizedName = "MANAGER",
        };

        MappingAssert.EntityCopiedToDto(role, role.ToRoleResponseDto());
    }
}
