import { AddStockBikeModelFormData } from "@/app/presentation/forms/models/stock/bike-models/addStockBikeModelFormData";
import { apply, schema } from "@angular/forms/signals";
import {
  stockDescriptionValidationSchema,
  stockEanValidationSchema,
  stockPriceValidationSchema,
  stockRequiredIdValidationSchema,
  stockRequiredTextValidationSchema
} from "./stockSharedValidationSchema";

// Same rules for StockBikeModelAddDtoValidator and StockBikeModelUpdateDtoValidator.
// No "sale price >= purchase price" rule here, unlike Article.

const bikeModelNameMinChar: number = 1;
const bikeModelNameMaxChar: number = 100;
export const stockBikeModelNameValidationSchema = stockRequiredTextValidationSchema("Name", bikeModelNameMinChar, bikeModelNameMaxChar);

const bikeModelModelMinChar: number = 1;
const bikeModelModelMaxChar: number = 100;
export const stockBikeModelModelValidationSchema = stockRequiredTextValidationSchema("Model", bikeModelModelMinChar, bikeModelModelMaxChar);

export const stockBikeModelValidationSchema = schema<AddStockBikeModelFormData>((bikeModel) => {
  apply(bikeModel.name, stockBikeModelNameValidationSchema),
  apply(bikeModel.brandId, stockRequiredIdValidationSchema("Brand")),
  apply(bikeModel.model, stockBikeModelModelValidationSchema),
  apply(bikeModel.description, stockDescriptionValidationSchema),
  apply(bikeModel.categoryId, stockRequiredIdValidationSchema("Category")),
  apply(bikeModel.purchasePriceExclVat, stockPriceValidationSchema("Purchase price", true)),
  apply(bikeModel.salePriceInclVat, stockPriceValidationSchema("Sale price", false)),
  apply(bikeModel.vatRateId, stockRequiredIdValidationSchema("VAT rate")),
  apply(bikeModel.ean, stockEanValidationSchema)
});
