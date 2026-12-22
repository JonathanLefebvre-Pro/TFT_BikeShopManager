using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Extensions;

public static class UsersExtension
{
    public static bool IsSameIdentity(ExistingUser existingUser, User newUser)
    {
        return string.Equals(
                existingUser.Contact.Email,
                newUser.Contact.Email,
                StringComparison.OrdinalIgnoreCase
            )
            && string.Equals(
                existingUser.Person.FirstName,
                newUser.Person.FirstName,
                StringComparison.OrdinalIgnoreCase
            )
            && string.Equals(
                existingUser.Person.LastName,
                newUser.Person.LastName,
                StringComparison.OrdinalIgnoreCase
            )
            && (
                existingUser.Person.BirthDate is null
                || newUser.Person.BirthDate is null
                || existingUser.Person.BirthDate == newUser.Person.BirthDate
            );
    }
}
