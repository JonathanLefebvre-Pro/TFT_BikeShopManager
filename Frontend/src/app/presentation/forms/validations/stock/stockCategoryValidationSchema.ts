import { AddStockCategoryFormData } from "@/app/presentation/forms/models/stock/categories/addStockCategoryFormData";
import { apply, schema } from "@angular/forms/signals";
import {
  stockDescriptionValidationSchema,
  stockEnumNameValidationSchema,
  stockOptionalIdValidationSchema,
  stockRequiredTextValidationSchema
} from "./stockSharedValidationSchema";

// Same rules for StockCategoryAddDtoValidator and StockCategoryUpdateDtoValidator.

const categoryNameMinChar: number = 1;
const categoryNameMaxChar: number = 50;
export const stockCategoryNameValidationSchema = stockRequiredTextValidationSchema("Name", categoryNameMinChar, categoryNameMaxChar);

// C# enum ECategoryDomain (IsEnumName, case insensitive)
export const STOCK_CATEGORY_DOMAINS: readonly string[] = ["Article", "Bike"];

const domainMinChar: number = 1;
const domainMaxChar: number = 50;
export const stockCategoryDomainValidationSchema = schema<string>((domain) => {
  apply(domain, stockRequiredTextValidationSchema("Domain", domainMinChar, domainMaxChar)),
  apply(domain, stockEnumNameValidationSchema("Domain", STOCK_CATEGORY_DOMAINS, false))
});

export const stockCategoryValidationSchema = schema<AddStockCategoryFormData>((category) => {
  apply(category.name, stockCategoryNameValidationSchema),
  apply(category.description, stockDescriptionValidationSchema),
  apply(category.parentCategoryId, stockOptionalIdValidationSchema("Parent category")),
  apply(category.domain, stockCategoryDomainValidationSchema)
});
