import { Component, inject, input, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockBikeModelAddDto } from '@appCore/dtos/stock/bike-models/stockBikeModelAddDto';
import { StockBikeModelFormFields } from '@components/stock/bike-models/stock-bike-model-form-fields/stock-bike-model-form-fields';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { AddStockBikeModelFormData } from '@forms/models/stock/bike-models/addStockBikeModelFormData';
import { stockBikeModelValidationSchema } from '@forms/validations/stock/stockBikeModelValidationSchema';
import { DEFAULT_ERROR_MESSAGE } from '@infrastructure/utilities/api-error-utility';
import { StockBikeModelFormDtoMapper } from '@mappers/stock/bike-models/stock-bike-model-form-dto-mapper';

// Presentational form : emits the DTO, the page calls the service.
// The fields themselves are in StockBikeModelFormFields (shared with the edit panel).
@Component({
  imports: [StockBikeModelFormFields, FormRoot],
  selector: 'app-stock-bike-model-add-panel',
  styleUrl: './stock-bike-model-add-panel.scss',
  templateUrl: './stock-bike-model-add-panel.html',
})
export class StockBikeModelAddPanel {
  private readonly formDtoMapper = inject(StockBikeModelFormDtoMapper);

  public readonly brands = input.required<StockBrand[]>();
  public readonly categories = input.required<StockCategory[]>();
  public readonly vatRates = input.required<StockVatRate[]>();

  public onAddStockBikeModelEvent = output<StockBikeModelAddDto>();
  public onCancelAddStockBikeModelEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  // Ids at 0 = nothing selected, prices at NaN = empty field (both refused by the validation).
  private readonly INITIAL_MODEL: AddStockBikeModelFormData = {
    name: '',
    brandId: 0,
    model: '',
    description: '',
    categoryId: 0,
    purchasePriceExclVat: NaN,
    salePriceInclVat: NaN,
    vatRateId: 0,
    ean: '',
  };
  protected bikeModelModel = signal<AddStockBikeModelFormData>({ ...this.INITIAL_MODEL });

  protected bikeModelForm = form(
    this.bikeModelModel,
    (schemaPath) => {
      apply(schemaPath, stockBikeModelValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onAddStockBikeModelEvent.emit(this.formDtoMapper.ToStockBikeModelAddDto(model().value()));
        },
      },
    },
  );

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelAddStockBikeModelEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.bikeModelForm().reset({ ...this.INITIAL_MODEL });
  }
}
