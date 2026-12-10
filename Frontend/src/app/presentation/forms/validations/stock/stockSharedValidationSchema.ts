import { maxLength, min, minLength, pattern, required, schema, validate } from "@angular/forms/signals";

// Rules shared by several stock resources (aligned with the backend FluentValidation validators).
// Factories take the field label so that each form displays its own message.

//Validation : required text (NotEmpty + MinimumLength + MaximumLength)
export const stockRequiredTextValidationSchema = (label: string, minChar: number, maxChar: number) =>
  schema<string>((text) => {
    required(text, { message: `${label} is required !` }),
    minLength(text, minChar, { message: `${label} min length : ${minChar} !` }),
    maxLength(text, maxChar, { message: `${label} max length : ${maxChar} !` })
  });

//Validation : optional text (MaximumLength only)
export const stockOptionalTextValidationSchema = (label: string, maxChar: number) =>
  schema<string>((text) => {
    maxLength(text, maxChar, { message: `${label} max length : ${maxChar} !` })
  });

//Validation : Description (shared by Article, BikeModel, Category)
const descriptionMaxChar: number = 255;
export const stockDescriptionValidationSchema = stockOptionalTextValidationSchema("Description", descriptionMaxChar);

//Validation : required foreign key (NotEmpty + GreaterThan(0))
export const stockRequiredIdValidationSchema = (label: string) =>
  schema<number>((id) => {
    required(id, { message: `${label} is required !` }),
    min(id, 1, { message: `${label} is required !` })
  });

//Validation : optional foreign key (GreaterThan(0), null allowed)
export const stockOptionalIdValidationSchema = (label: string) =>
  schema<number | null>((id) => {
    min(id, 1, { message: `${label} must be greater than 0 !` })
  });

//Helper : C# PrecisionScale(precision, scale, ignoreTrailingZeros: true)
// => max (precision - scale) digits before the decimal point, max scale digits after
export const isValidPrecisionScale = (value: number, precision: number, scale: number): boolean =>
  new RegExp(`^\\d{1,${precision - scale}}(\\.\\d{1,${scale}})?$`).test(String(Math.abs(value)));

//Validation : price, DECIMAL(10, 2)
const pricePrecision: number = 10;
const priceScale: number = 2;
export const stockPriceValidationSchema = (label: string, isZeroAllowed: boolean) =>
  schema<number>((price) => {
    required(price, { message: `${label} is required !` }),
    min(price, 0, { message: `${label} must be greater than or equal to 0 !` }),
    validate(price, ({ value }) => {
      const price = value();
      if (Number.isNaN(price) || price < 0) return undefined;
      // NotEmpty() on a decimal rejects 0
      if (!isZeroAllowed && price === 0) return { kind: 'min', message: `${label} must be greater than 0 !` };
      if (!isValidPrecisionScale(price, pricePrecision, priceScale))
        return { kind: 'precisionScale', message: `${label} : max ${pricePrecision - priceScale} digits and ${priceScale} decimals !` };
      return undefined;
    })
  });

//Validation : EAN-13, same as the C# MustBeValidEan13 extension (optional : 13 digits + GS1 check digit, weights 1, 3, 1, 3...)
const eanLength: number = 13;
export const stockEanValidationSchema = schema<string>((ean) => {
  pattern(ean, new RegExp(`^[0-9]{${eanLength}}$`), { message: `EAN must contain exactly ${eanLength} digits !` }),
  validate(ean, ({ value }) => {
    const ean = value();
    if (!ean || !/^[0-9]{13}$/.test(ean)) return undefined;
    const digits = [...ean].map(Number);
    const sum = digits.slice(0, 12).reduce((acc, digit, index) => acc + digit * (index % 2 === 0 ? 1 : 3), 0);
    const checkDigit = (10 - (sum % 10)) % 10;
    if (checkDigit !== digits[12]) return { kind: 'ean13', message: "EAN check digit is invalid !" };
    return undefined;
  })
});

//Validation : value from a C# enum (IsEnumName)
export const stockEnumNameValidationSchema = (label: string, names: readonly string[], caseSensitive: boolean) =>
  schema<string>((text) => {
    validate(text, ({ value }) => {
      const text = value();
      if (!text) return undefined;
      const isValid = caseSensitive
        ? names.includes(text)
        : names.some((name) => name.toLowerCase() === text.toLowerCase());
      if (!isValid) return { kind: 'enum', message: `${label} must be ${names.join(' | ')} !` };
      return undefined;
    })
  });
