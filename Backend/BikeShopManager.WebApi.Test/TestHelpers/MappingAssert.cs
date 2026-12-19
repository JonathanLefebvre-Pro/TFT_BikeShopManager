using System.Reflection;

namespace BikeShopManager.WebApi.Test;

/// <summary>
/// Reflection based assertions for the mappers : every property of the DTO must be found,
/// with the same name and the same value, on the other side of the mapping.
/// A property added to a DTO but forgotten in its mapper makes the test fail.
/// </summary>
internal static class MappingAssert
{
    /// <summary>DTO -> entity (Add / Update mappers) : every DTO property is copied to the entity.</summary>
    /// <param name="allowDefault">DTO properties allowed to keep their default value (ex : the second owner of an Image).</param>
    /// <param name="ignored">DTO properties that are not part of this entity (ex : VatNumber is not a User field).</param>
    public static void DtoCopiedToEntity(
        object dto,
        object entity,
        string[]? allowDefault = null,
        string[]? ignored = null
    ) => Compare(dto, entity, dtoIsSource: true, allowDefault ?? [], ignored ?? []);

    /// <summary>Entity -> DTO (Response mappers) : every DTO property is filled from the entity.</summary>
    public static void EntityCopiedToDto(
        object entity,
        object dto,
        string[]? allowDefault = null,
        string[]? ignored = null
    ) => Compare(dto, entity, dtoIsSource: false, allowDefault ?? [], ignored ?? []);

    /// <summary>
    /// Checks each public property of the DTO against the property of the same name on the other object : it
    /// must exist, have the same value, and the source value must not be a default one unless allowed.
    /// </summary>
    private static void Compare(
        object dto,
        object other,
        bool dtoIsSource,
        string[] allowDefault,
        string[] ignored
    )
    {
        string dtoName = dto.GetType().Name;
        string otherName = other.GetType().Name;

        foreach (
            PropertyInfo dtoProperty in dto.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        )
        {
            string name = dtoProperty.Name;
            if (ignored.Contains(name))
                continue;

            PropertyInfo? otherProperty = other.GetType().GetProperty(name);
            Assert.True(
                otherProperty is not null,
                $"{otherName} has no property '{name}' (found on {dtoName})."
            );

            object? dtoValue = dtoProperty.GetValue(dto);
            object? otherValue = otherProperty!.GetValue(other);
            object? sourceValue = dtoIsSource ? dtoValue : otherValue;

            // With a default value in the test data, a forgotten mapping would go unnoticed
            Assert.False(
                !allowDefault.Contains(name) && IsDefault(sourceValue),
                $"Test data : '{name}' has its default value, fill it to really test its mapping."
            );

            Assert.True(
                Equals(dtoValue, otherValue),
                $"'{name}' is not mapped : {dtoName} = '{dtoValue}', {otherName} = '{otherValue}'."
            );
        }
    }

    /// <summary>
    /// Returns true when the value is null or the default value of its type (0, false, etc.).
    /// </summary>
    private static bool IsDefault(object? value) =>
        value is null
        || (value.GetType().IsValueType && value.Equals(Activator.CreateInstance(value.GetType())));
}
