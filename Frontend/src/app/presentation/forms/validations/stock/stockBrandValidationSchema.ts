import { AddStockBrandFormData } from "@/app/presentation/forms/models/stock/brands/addStockBrandFormData";
import { apply, schema } from "@angular/forms/signals";
import { stockRequiredTextValidationSchema } from "./stockSharedValidationSchema";

// Same rules for StockBrandAddDtoValidator and StockBrandUpdateDtoValidator.

const brandNameMinChar: number = 2;
const brandNameMaxChar: number = 50;
export const stockBrandNameValidationSchema = stockRequiredTextValidationSchema("Name", brandNameMinChar, brandNameMaxChar);

export const stockBrandValidationSchema = schema<AddStockBrandFormData>((brand) => {
  apply(brand.name, stockBrandNameValidationSchema)
});
