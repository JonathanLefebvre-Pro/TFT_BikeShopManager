using BikeShopManager.Domain.Entities;
using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.ValueObjects;
using BikeShopManager.WebApi.Dtos;

namespace BikeShopManager.WebApi.Mappers;

public static class EmployeeDtoMapper
{
    public static EmployeeResponseDto ToEmployeeResponseDto(this Employee entity)
    {
        return new EmployeeResponseDto()
        {
            #region Employee
            EmployeeId = entity.Id,
            HiredAt = entity.HiredAt,
            ContractEndAt = entity.ContractEndAt,
            IsActive = entity.IsActive,
            #endregion

            #region User
            FirstName = entity.User.Person.FirstName,
            LastName = entity.User.Person.LastName,
            Email = entity.User.Contact.Email,
            PhoneNumber = entity.User.Contact.PhoneNumber,
            Address = entity.User.Address.Street,
            City = entity.User.Address.City,
            ZipCode = entity.User.Address.ZipCode,
            Country = entity.User.Address.Country,
            BirthDate = entity.User.Person.BirthDate,
            #endregion

            #region Role
            RoleId = entity.Role.Id,
            RoleName = entity.Role.Name,
            NormalizedRoleName = entity.Role.NormalizedName,
            #endregion
        };
    }

    public static IEnumerable<EmployeeResponseDto> ToEmployeeResponseDtos(
        this IEnumerable<Employee> entities
    )
    {
        List<EmployeeResponseDto> dtos = new List<EmployeeResponseDto>();
        foreach (Employee employee in entities)
            dtos.Add(employee.ToEmployeeResponseDto());

        return dtos;
    }

    public static Employee ToEmployeeEntity(this EmployeeUpdateDto dto)
    {
        return Employee.Create(0, 0, dto.HiredAt, dto.ContractEndAt);
    }

    public static User ToUserEntity(this EmployeeUpdateDto dto)
    {
        return User.Create(
            0,
            new Person()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                BirthDate = dto.BirthDate,
            },
            new Contact() { PhoneNumber = dto.PhoneNumber, Email = dto.Email },
            new Address()
            {
                Street = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                Country = dto.Country,
            },
            false
        );
    }

    public static Employee ToEmployeeEntity(this EmployeeAddDto dto)
    {
        Employee employee = Employee.Create(0, 0, dto.HiredAt, dto.ContractEndAt);
        employee.UpdatePassword(dto.Password);
        return employee;
    }

    public static User ToUserEntity(this EmployeeAddDto dto)
    {
        return User.Create(
            0,
            new Person()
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
            false
        );
    }
}
