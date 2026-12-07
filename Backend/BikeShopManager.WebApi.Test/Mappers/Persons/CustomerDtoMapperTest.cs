using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Mappers;

namespace BikeShopManager.WebApi.Test;

public class CustomerDtoMapperTest
{
    // Fields of Persons.Users : they go to the User entity, VatNumber goes to the Customer entity
    private static readonly string[] CustomerOnlyFields = ["VatNumber"];

    private static CustomerAddDto FullAddDto() =>
        CustomerAddDtoFactory.Valid(d =>
        {
            d.VatNumber = "BE0123456789";
            d.Address = "Rue de la Gare 12";
            d.City = "Namur";
            d.ZipCode = "5000";
            d.Country = "Belgique";
            d.BirthDate = new DateOnly(1985, 6, 21);
            d.AllowMarketing = true;
        });

    private static CustomerUpdateDto FullUpdateDto() =>
        CustomerUpdateDtoFactory.Valid(d =>
        {
            d.VatNumber = "BE0123456789";
            d.Address = "Rue de la Gare 12";
            d.City = "Namur";
            d.ZipCode = "5000";
            d.Country = "Belgique";
            d.BirthDate = new DateOnly(1985, 6, 21);
            d.AllowMarketing = true;
        });

    [Fact]
    public void AddDto_ToUserEntity_ShouldCopyEveryUserField()
    {
        var dto = FullAddDto();

        MappingAssert.DtoCopiedToEntity(dto, dto.ToUserEntity(), ignored: CustomerOnlyFields);
    }

    [Fact]
    public void AddDto_ToCustomerEntity_ShouldCopyVatNumber()
    {
        var dto = FullAddDto();

        Assert.Equal("BE0123456789", dto.ToCustomerEntity().VatNumber);
    }

    [Fact]
    public void UpdateDto_ToUserEntity_ShouldCopyEveryUserField()
    {
        var dto = FullUpdateDto();

        MappingAssert.DtoCopiedToEntity(dto, dto.ToUserEntity(), ignored: CustomerOnlyFields);
    }

    [Fact]
    public void UpdateDto_ToCustomerEntity_ShouldCopyVatNumber()
    {
        var dto = FullUpdateDto();

        Assert.Equal("BE0123456789", dto.ToCustomerEntity().VatNumber);
    }

    [Fact]
    public void AddDto_WithoutEmail_ShouldKeepEmailNull()
    {
        // A customer does not need an email : null must not become an empty string (UX_Users_Email)
        var dto = CustomerAddDtoFactory.Valid(d => d.Email = null);

        Assert.Null(dto.ToUserEntity().Email);
    }

    [Fact]
    public void ToCustomerResponseDto_ShouldCopyCustomerAndUserFields()
    {
        var customer = new Customer
        {
            Id = 7,
            UserId = 12,
            VatNumber = "BE0123456789",
            IsActive = true,
            User = new User
            {
                Id = 12,
                FirstName = "Jean",
                LastName = "Dupont",
                Email = "jean.dupont@example.com",
                PhoneNumber = "0475 12 34 56",
                Address = "Rue de la Gare 12",
                City = "Namur",
                ZipCode = "5000",
                Country = "Belgique",
                BirthDate = new DateOnly(1985, 6, 21),
                AllowMarketing = true,
            },
        };

        var dto = customer.ToCustomerResponseDto();

        Assert.Equal(7, dto.CustomerId);
        Assert.Equal(12, dto.UserId);
        Assert.Equal("BE0123456789", dto.VatNumber);
        Assert.True(dto.IsActive);
        MappingAssert.EntityCopiedToDto(
            customer.User,
            dto,
            ignored: ["CustomerId", "UserId", "VatNumber", "IsActive"]
        );
    }

    [Fact]
    public void ToIEnumerableCustomerResponseDtos_ShouldKeepCountAndOrder()
    {
        var customers = new[] { 3, 1, 2 }.Select(id => new Customer
        {
            Id = id,
            User = new User { FirstName = "Jean", LastName = "Dupont" },
        });

        var dtos = customers.ToIEnumerableCustomerResponseDtos();

        Assert.Equal([3, 1, 2], dtos.Select(dto => dto.CustomerId));
    }
}
