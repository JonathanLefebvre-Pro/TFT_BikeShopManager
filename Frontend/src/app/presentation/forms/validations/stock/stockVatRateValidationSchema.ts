import { AddStockVatRateFormData } from "@/app/presentation/forms/models/stock/vat-rates/addStockVatRateFormData";
import { apply, max, min, required, schema, validate } from "@angular/forms/signals";
import { isValidPrecisionScale, stockRequiredTextValidationSchema } from "./stockSharedValidationSchema";

// Same rules for StockVatRateAddDtoValidator and StockVatRateUpdateDtoValidator.

const labelMinChar: number = 2;
const labelMaxChar: number = 50;
export const stockVatRateLabelValidationSchema = stockRequiredTextValidationSchema("Label", labelMinChar, labelMaxChar);

// SQL : CK_VatRates_Rate => 0 <= Rate <= 100 (0 is allowed, ex : 0% VAT exemption), DECIMAL(5, 2)
const rateMinValue: number = 0;
const rateMaxValue: number = 100;
const ratePrecision: number = 5;
const rateScale: number = 2;
export const stockVatRateRateValidationSchema = schema<number>((rate) => {
  required(rate, { message: "Rate is required !" }),
  min(rate, rateMinValue, { message: `Rate min value : ${rateMinValue} !` }),
  max(rate, rateMaxValue, { message: `Rate max value : ${rateMaxValue} !` }),
  validate(rate, ({ value }) => {
    const rate = value();
    if (Number.isNaN(rate) || rate < rateMinValue || rate > rateMaxValue) return undefined;
    if (!isValidPrecisionScale(rate, ratePrecision, rateScale))
      return { kind: 'precisionScale', message: `Rate : max ${rateScale} decimals !` };
    return undefined;
  })
});

export const stockVatRateValidationSchema = schema<AddStockVatRateFormData>((vatRate) => {
  apply(vatRate.label, stockVatRateLabelValidationSchema),
  apply(vatRate.rate, stockVatRateRateValidationSchema)
});
