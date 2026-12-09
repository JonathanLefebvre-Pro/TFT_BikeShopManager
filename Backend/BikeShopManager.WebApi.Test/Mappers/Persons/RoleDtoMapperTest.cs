using BikeShopManager.Domain.Entities;
using BikeShopManager.WebApi.Mappers;

namespace BikeShopManager.WebApi.Test;

public class RoleDtoMapperTest
{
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
