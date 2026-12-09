using FluentValidation.Results;

namespace BikeShopManager.AppCore.Test;

internal static class ValidationAssert
{
    /// <summary>
    /// Asserts that exactly one rule failed, with the expected message : this checks that the
    /// right rule rejected the entity, and that the cascade stopped after it.
    /// </summary>
    public static void SingleError(ValidationResult result, string expectedMessage)
    {
        Assert.False(result.IsValid);
        Assert.Equal(expectedMessage, Assert.Single(result.Errors).ErrorMessage);
    }
}
