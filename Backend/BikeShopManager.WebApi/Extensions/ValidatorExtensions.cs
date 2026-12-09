using FluentValidation;

namespace BikeShopManager.WebApi.Extensions;

public static class ValidatorExtensions
{
    public static bool BeValidBirthDate(DateOnly? birthdate)
    {
        return birthdate is null
            || (
                birthdate <= DateOnly.FromDateTime(DateTime.Today)
                && birthdate > new DateOnly(1920, 01, 01)
            );
    }

    /// <summary>
    /// Validates a GS1 EAN-13 code (a null value is considered valid : the EAN is optional).
    /// <para>1. Format : exactly 13 digits (matches the SQL constraint CK_*_EAN and NVARCHAR(13)).</para>
    /// <para>2. Check digit : the first 12 digits are weighted alternately 1, 3, 1, 3...
    /// The check digit is (10 - (sum % 10)) % 10 and must equal the 13th digit.</para>
    /// <example>4006381333931 : sum = 89, check digit = (10 - 9) % 10 = 1 => valid.</example>
    /// </summary>
    public static IRuleBuilderOptions<T, string?> MustBeValidEan13<T>(
        this IRuleBuilder<T, string?> ruleBuilder
    )
    {
        return ruleBuilder
            .Matches(@"^[0-9]{13}$")
            .WithMessage("EAN must contain exactly 13 digits.")
            .Must(ean => ean is null || HasValidEan13CheckDigit(ean))
            .WithMessage("EAN check digit is invalid.");
    }

    private static bool HasValidEan13CheckDigit(string ean)
    {
        if (ean.Length != 13 || !ean.All(char.IsAsciiDigit))
            return false;

        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = ean[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checkDigit = (10 - (sum % 10)) % 10;
        return checkDigit == ean[12] - '0';
    }

    /// <summary>
    /// Password rule shared by every DTO that carries a password (employee creation, login,
    /// password update) : a password accepted at creation must always be accepted at login.
    /// </summary>
    public const int PasswordMinLength = 5;
    public const int PasswordMaxLength = 100;

    public static IRuleBuilderOptions<T, string> MustBeValidPassword<T>(
        this IRuleBuilder<T, string> ruleBuilder
    )
    {
#warning //TODO : Check for best practice password validation (single place for every password DTO)
        return ruleBuilder
            .NotEmpty()
            .WithMessage("The {PropertyName} is required.")
            .MinimumLength(PasswordMinLength)
            .MaximumLength(PasswordMaxLength);
    }

    /// <summary>
    /// Validates a phone number, Belgian or foreign (a null value is considered valid : the phone is optional).
    /// <para>1. Format : optional international prefix (+ or 00), then digits separated by
    /// spaces, dots, slashes, dashes or parentheses (ex : 0475 12 34 56, +32 (0)2 123 45 67, +33 6 12 34 56 78).</para>
    /// <para>2. Length : 8 to 15 digits, without the 00 prefix (15 is the E.164 maximum).</para>
    /// </summary>
    public static IRuleBuilderOptions<T, string?> MustBeValidPhoneNumber<T>(
        this IRuleBuilder<T, string?> ruleBuilder
    )
    {
        return ruleBuilder
            .Matches(@"^(?:\+|00)?\(?[0-9](?:[ ./()-]{0,2}[0-9])*$")
            .WithMessage("Phone number contains invalid characters.")
            .Must(phone => phone is null || HasValidPhoneDigitCount(phone))
            .WithMessage("Phone number must contain between 8 and 15 digits.");
    }

    private static bool HasValidPhoneDigitCount(string phone)
    {
        string digits = new string(phone.Where(char.IsAsciiDigit).ToArray());
        if (phone.StartsWith("00"))
            digits = digits[2..];

        return digits.Length is >= 8 and <= 15;
    }
}
