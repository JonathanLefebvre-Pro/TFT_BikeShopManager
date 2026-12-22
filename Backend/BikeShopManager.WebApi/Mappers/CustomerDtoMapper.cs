using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects;
using BikeShopManager.WebApi.Dtos;

namespace BikeShopManager.WebApi.Mappers;

public static class CustomerDtoMapper
{
    public static CustomerResponseDto ToCustomerResponseDto(this Customer entity)
    {
        return new CustomerResponseDto()
        {
            CustomerId = entity.Id,
            VatNumber = entity.VatNumber,
            IsActive = entity.IsActive,
            UserId = entity.UserId,
            FirstName = entity.User.Person.FirstName,
            LastName = entity.User.Person.LastName,
            Email = entity.User.Contact.Email,
            PhoneNumber = entity.User.Contact.PhoneNumber,
            Address = entity.User.Address.Street,
            City = entity.User.Address.City,
            ZipCode = entity.User.Address.ZipCode,
            Country = entity.User.Address.Country,
            BirthDate = entity.User.Person.BirthDate,
            AllowMarketing = entity.User.AllowMarketing,
        };
    }

    public static IEnumerable<CustomerResponseDto> ToCustomerResponseDtos(
        this IEnumerable<Customer> entities
    )
    {
        List<CustomerResponseDto> dtos = new List<CustomerResponseDto>();
        foreach (Customer customer in entities)
            dtos.Add(customer.ToCustomerResponseDto());
        return dtos;
    }

    public static Customer ToCustomerEntity(this CustomerUpdateDto dto)
    {
        return Customer.Create(0, 0, dto.VatNumber);
    }

    public static User ToUserEntity(this CustomerUpdateDto dto)
    {
        return User.Create(
            0,
            new Person
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                BirthDate = dto.BirthDate,
            },
            new Contact() { Email = dto.Email, PhoneNumber = dto.PhoneNumber },
            new Address()
            {
                Street = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                Country = dto.Country,
            },
            dto.AllowMarketing
        );
    }

    public static Customer ToCustomerEntity(this CustomerAddDto dto)
    {
        return Customer.Create(0, 0, dto.VatNumber);
    }

    public static User ToUserEntity(this CustomerAddDto dto)
    {
        return User.Create(
            0,
            new Person
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                BirthDate = dto.BirthDate,
            },
            new Contact() { Email = dto.Email, PhoneNumber = dto.PhoneNumber },
            new Address()
            {
                Street = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                Country = dto.Country,
            },
            dto.AllowMarketing
        );
    }
}
