import { AddStockArticleFormData } from "@/app/presentation/forms/models/stock/articles/addStockArticleFormData";
import { apply, max, min, required, schema, validate } from "@angular/forms/signals";
import {
  stockDescriptionValidationSchema,
  stockEanValidationSchema,
  stockPriceValidationSchema,
  stockRequiredIdValidationSchema,
  stockRequiredTextValidationSchema
} from "./stockSharedValidationSchema";

// Same rules for StockArticleAddDtoValidator and StockArticleUpdateDtoValidator :
// AddStockArticleFormData and UpdateStockArticleFormData share the same shape.

const articleNameMinChar: number = 2;
const articleNameMaxChar: number = 100;
export const stockArticleNameValidationSchema = stockRequiredTextValidationSchema("Name", articleNameMinChar, articleNameMaxChar);

//Validation : quantities (int, >= 0, 0 is a valid quantity)
const quantityMaxValue: number = 9999;
const stockQuantityValidationSchema = (label: string) =>
  schema<number>((quantity) => {
    required(quantity, { message: `${label} is required !` }),
    min(quantity, 0, { message: `${label} must be greater than or equal to 0 !` }),
    validate(quantity, ({ value }) => {
      const quantity = value();
      if (Number.isNaN(quantity) || Number.isInteger(quantity)) return undefined;
      return { kind: 'integer', message: `${label} must be an integer !` };
    })
  });
export const stockAvailableQuantityValidationSchema = stockQuantityValidationSchema("Available quantity");
export const stockMinQuantityValidationSchema = stockQuantityValidationSchema("Min quantity");

//Validation : MaxQuantity (optional : null or 0 means "no maximum", 0 is sent as null by StockArticleFormDtoMapper)
export const stockMaxQuantityValidationSchema = schema<number | null>((maxQuantity) => {
  min(maxQuantity, 0, { message: "Max quantity must be greater than or equal to 0 !" }),
  max(maxQuantity, quantityMaxValue, { message: `Max quantity max value : ${quantityMaxValue} !` }),
  validate(maxQuantity, ({ value }) => {
    const maxQuantity = value();
    if (maxQuantity === null || Number.isNaN(maxQuantity) || Number.isInteger(maxQuantity)) return undefined;
    return { kind: 'integer', message: "Max quantity must be an integer !" };
  })
});

export const stockArticleValidationSchema = schema<AddStockArticleFormData>((article) => {
  apply(article.name, stockArticleNameValidationSchema),
  apply(article.brandId, stockRequiredIdValidationSchema("Brand")),
  apply(article.description, stockDescriptionValidationSchema),
  apply(article.categoryId, stockRequiredIdValidationSchema("Category")),
  // A purchase price of 0 is allowed (ex : free item from a supplier)
  apply(article.purchasePriceExclVat, stockPriceValidationSchema("Purchase price", true)),
  // NotEmpty() on the sale price => 0 is rejected
  apply(article.salePriceInclVat, stockPriceValidationSchema("Sale price", false)),
  apply(article.vatRateId, stockRequiredIdValidationSchema("VAT rate")),
  apply(article.availableQuantity, stockAvailableQuantityValidationSchema),
  apply(article.minQuantity, stockMinQuantityValidationSchema),
  apply(article.maxQuantity, stockMaxQuantityValidationSchema),
  apply(article.ean, stockEanValidationSchema),

  // Business rule : no sale at a loss (simple comparison, VAT is not deducted)
  min(article.salePriceInclVat, ({ valueOf }) => valueOf(article.purchasePriceExclVat), {
    message: "Sale price must be greater than or equal to purchase price !"
  }),
  // Business rule : the available stock cannot exceed the maximum quantity (when defined, 0 = no maximum)
  max(article.availableQuantity, ({ valueOf }) => valueOf(article.maxQuantity) || undefined, {
    message: "Available quantity must be less than or equal to max quantity !"
  }),
  // SQL : CK_Articles_Quantities (MaxQuantity IS NULL OR MaxQuantity >= MinQuantity), 0 = no maximum
  validate(article.maxQuantity, ({ value, valueOf }) => {
    const maxQuantity = value();
    if (!maxQuantity || maxQuantity >= valueOf(article.minQuantity)) return undefined;
    return { kind: 'min', message: "Max quantity must be greater than or equal to min quantity !" };
  })
});
