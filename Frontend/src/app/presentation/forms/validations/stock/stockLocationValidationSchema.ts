import { AddStockLocationFormData } from "@/app/presentation/forms/models/stock/locations/addStockLocationFormData";
import { apply, schema } from "@angular/forms/signals";
import { stockRequiredTextValidationSchema } from "./stockSharedValidationSchema";

// Same rules for StockLocationAddDtoValidator and StockLocationUpdateDtoValidator.

const locationNameMinChar: number = 5;
const locationNameMaxChar: number = 50;
export const stockLocationNameValidationSchema = stockRequiredTextValidationSchema("Name", locationNameMinChar, locationNameMaxChar);

export const stockLocationValidationSchema = schema<AddStockLocationFormData>((location) => {
  apply(location.name, stockLocationNameValidationSchema)
});
