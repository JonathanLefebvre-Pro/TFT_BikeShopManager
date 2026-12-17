using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Mappers;

namespace BikeShopManager.WebApi.Test;

public class CustomerDtoMapperTest
{
    // Fields of Persons.Users : they go to the User entity, VatNumber goes to the Customer entity
    private static readonly string[] CustomerOnlyFields = ["VatNumber"];

    /// <summary>
    /// Builds a valid <c>CustomerAddDto</c> with every optional field filled, so that no property is left
    /// unchecked.
    /// </summary>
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

    /// <summary>
    /// Builds a valid <c>CustomerUpdateDto</c> with every optional field filled, so that no property is left
    /// unchecked.
    /// </summary>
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

    /// <summary>
    /// Checks that the add DTO copies every field except VatNumber into the User entity.
    /// </summary>
    [Fact]
    public void AddDto_ToUserEntity_ShouldCopyEveryUserField()
    {
        var dto = FullAddDto();

        MappingAssert.DtoCopiedToEntity(dto, dto.ToUserEntity(), ignored: CustomerOnlyFields);
    }

    /// <summary>
    /// Checks that the add DTO copies the VAT number into the Customer entity.
    /// </summary>
    [Fact]
    public void AddDto_ToCustomerEntity_ShouldCopyVatNumber()
    {
        var dto = FullAddDto();

        Assert.Equal("BE0123456789", dto.ToCustomerEntity().VatNumber);
    }

    /// <summary>
    /// Checks that the update DTO copies every field except VatNumber into the User entity.
    /// </summary>
    [Fact]
    public void UpdateDto_ToUserEntity_ShouldCopyEveryUserField()
    {
        var dto = FullUpdateDto();

        MappingAssert.DtoCopiedToEntity(dto, dto.ToUserEntity(), ignored: CustomerOnlyFields);
    }

    /// <summary>
    /// Checks that the update DTO copies the VAT number into the Customer entity.
    /// </summary>
    [Fact]
    public void UpdateDto_ToCustomerEntity_ShouldCopyVatNumber()
    {
        var dto = FullUpdateDto();

        Assert.Equal("BE0123456789", dto.ToCustomerEntity().VatNumber);
    }

    /// <summary>
    /// Checks that a missing email stays null in the User entity instead of becoming an empty string.
    /// </summary>
    [Fact]
    public void AddDto_WithoutEmail_ShouldKeepEmailNull()
    {
        // A customer does not need an email : null must not become an empty string (UX_Users_Email)
        var dto = CustomerAddDtoFactory.Valid(d => d.Email = null);

        Assert.Null(dto.ToUserEntity().Email);
    }

    /// <summary>
    /// Checks that the response DTO takes the customer fields from the Customer and the identity fields from
    /// its User.
    /// </summary>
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

    /// <summary>
    /// Checks that mapping a list of customers keeps the number of items and their order.
    /// </summary>
    [Fact]
    public void ToIEnumerableCustomerResponseDtos_ShouldKeepCountAndOrder()
    {
        var customers = new[] { 3, 1, 2 }.Select(id => new Customer
        {
            Id = id,
            User = new User { FirstName = "Jean", LastName = "Dupont" },
        });

        var dtos = customers.ToCustomerResponseDtos();

        Assert.Equal([3, 1, 2], dtos.Select(dto => dto.CustomerId));
    }
}
