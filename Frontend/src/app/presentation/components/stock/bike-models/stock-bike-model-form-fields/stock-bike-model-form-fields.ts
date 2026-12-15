import { CurrencyPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { FieldTree } from '@angular/forms/signals';
import { FormNumberInput } from '@components/shared/form-number-input/form-number-input';
import { FormSelectInput } from '@components/shared/form-select-input/form-select-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { SelectOption } from '@forms/models/shared/selectOption';
import { AddStockBikeModelFormData } from '@forms/models/stock/bike-models/addStockBikeModelFormData';
import { getStockCategoryPath } from '@infrastructure/utilities/stock-category-utility';

// Fields of the bikeModel form, shared by the add and edit panels (Add and Update FormData have the same shape).
// The <form [formRoot]> and the submit buttons stay in the panels.
@Component({
  imports: [FormTextInput, FormNumberInput, FormSelectInput, CurrencyPipe],
  selector: 'app-stock-bike-model-form-fields',
  styleUrl: './stock-bike-model-form-fields.scss',
  templateUrl: './stock-bike-model-form-fields.html',
})
export class StockBikeModelFormFields {
  public readonly form = input.required<FieldTree<AddStockBikeModelFormData>>();
  public readonly brands = input.required<StockBrand[]>();
  public readonly categories = input.required<StockCategory[]>();
  public readonly vatRates = input.required<StockVatRate[]>();

  // Required ids : 0 = nothing selected, refused by stockRequiredIdValidationSchema.
  protected readonly emptyBrandOption: SelectOption<number> = { value: 0, label: '-- Select a brand --' };
  protected readonly emptyCategoryOption: SelectOption<number> = { value: 0, label: '-- Select a category --' };
  protected readonly emptyVatRateOption: SelectOption<number> = { value: 0, label: '-- Select a VAT rate --' };

  protected readonly brandOptions = computed<SelectOption<number>[]>(() =>
    this.brands()
      .map((b) => ({ value: b.id, label: b.name }))
      .sort((a, b) => a.label.localeCompare(b.label)),
  );

  // Only the categories of the "Bike" domain.
  protected readonly categoryOptions = computed<SelectOption<number>[]>(() =>
    this.categories()
      .filter((c) => c.domain.toLowerCase() === 'bike')
      .map((c) => ({ value: c.id, label: getStockCategoryPath(c, this.categories()) }))
      .sort((a, b) => a.label.localeCompare(b.label)),
  );

  protected readonly vatRateOptions = computed<SelectOption<number>[]>(() =>
    this.vatRates().map((v) => ({ value: v.id, label: `${v.label} (${v.rate} %)` })),
  );

  // Information only : sale price without VAT and margin, both excl. VAT.
  protected readonly salePriceExclVat = computed<number | null>(() => {
    const model = this.form()().value();
    const rate = this.vatRates().find((v) => v.id === model.vatRateId)?.rate;
    if (rate === undefined || !Number.isFinite(model.salePriceInclVat)) return null;
    return model.salePriceInclVat / (1 + rate / 100);
  });
  protected readonly marginExclVat = computed<number | null>(() => {
    const salePrice = this.salePriceExclVat();
    const purchasePrice = this.form()().value().purchasePriceExclVat;
    return salePrice === null || !Number.isFinite(purchasePrice) ? null : salePrice - purchasePrice;
  });
}
