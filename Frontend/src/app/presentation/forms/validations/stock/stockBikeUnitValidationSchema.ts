import { AddStockBikeUnitFormData } from "@/app/presentation/forms/models/stock/bike-units/addStockBikeUnitFormData";
import { apply, schema } from "@angular/forms/signals";
import {
  stockEnumNameValidationSchema,
  stockRequiredIdValidationSchema,
  stockRequiredTextValidationSchema
} from "./stockSharedValidationSchema";

// Same rules for StockBikeUnitAddDtoValidator and StockBikeUnitUpdateDtoValidator.

const serialNumberMinChar: number = 1;
const serialNumberMaxChar: number = 100;
export const stockSerialNumberValidationSchema = stockRequiredTextValidationSchema("Serial number", serialNumberMinChar, serialNumberMaxChar);

// C# enum EBikeUnitStatus (IsEnumName, case sensitive)
export const STOCK_BIKE_UNIT_STATUSES: readonly string[] = ["InStock", "Reserved", "Sold"];

const statusMinChar: number = 1;
const statusMaxChar: number = 50;
export const stockBikeUnitStatusValidationSchema = schema<string>((status) => {
  apply(status, stockRequiredTextValidationSchema("Status", statusMinChar, statusMaxChar)),
  apply(status, stockEnumNameValidationSchema("Status", STOCK_BIKE_UNIT_STATUSES, true))
});

export const stockBikeUnitValidationSchema = schema<AddStockBikeUnitFormData>((bikeUnit) => {
  apply(bikeUnit.bikeModelId, stockRequiredIdValidationSchema("Bike model")),
  apply(bikeUnit.serialNumber, stockSerialNumberValidationSchema),
  apply(bikeUnit.locationId, stockRequiredIdValidationSchema("Location")),
  apply(bikeUnit.status, stockBikeUnitStatusValidationSchema)
});
