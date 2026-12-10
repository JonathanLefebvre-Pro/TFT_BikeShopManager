import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockBikeModelUpdateDto } from '@appCore/dtos/stock/bike-models/stockBikeModelUpdateDto';
import { StockBikeModelFormFields } from '@components/stock/bike-models/stock-bike-model-form-fields/stock-bike-model-form-fields';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { UpdateStockBikeModelFormData } from '@forms/models/stock/bike-models/updateStockBikeModelFormData';
import { stockBikeModelValidationSchema } from '@forms/validations/stock/stockBikeModelValidationSchema';
import { DEFAULT_ERROR_MESSAGE } from '@infrastructure/utilities/api-error-utility';
import { StockBikeModelFormDtoMapper } from '@mappers/stock/bike-models/stock-bike-model-form-dto-mapper';

// Presentational form : emits the DTO, the page calls the service.
// The fields themselves are in StockBikeModelFormFields (shared with the add panel).
@Component({
  imports: [StockBikeModelFormFields, FormRoot],
  selector: 'app-stock-bike-model-edit-panel',
  styleUrl: './stock-bike-model-edit-panel.scss',
  templateUrl: './stock-bike-model-edit-panel.html',
})
export class StockBikeModelEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockBikeModelFormDtoMapper);

  public readonly bikeModel = input.required<StockBikeModel>();
  public readonly brands = input.required<StockBrand[]>();
  public readonly categories = input.required<StockCategory[]>();
  public readonly vatRates = input.required<StockVatRate[]>();

  public onUpdateStockBikeModelEvent = output<{ id: number; obj: StockBikeModelUpdateDto }>();
  public onCancelUpdateStockBikeModelEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  // Ids at 0 = nothing selected, prices at NaN = empty field (both refused by the validation).
  private readonly INITIAL_MODEL: UpdateStockBikeModelFormData = {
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
  protected bikeModelModel = signal<UpdateStockBikeModelFormData>({ ...this.INITIAL_MODEL });

  protected bikeModelForm = form(
    this.bikeModelModel,
    (schemaPath) => {
      apply(schemaPath, stockBikeModelValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockBikeModelEvent.emit({
            id: this.bikeModel().id,
            obj: this.formDtoMapper.ToStockBikeModelUpdateDto(model().value()),
          });
        },
      },
    },
  );

  public ngOnInit(): void {
    this.bikeModelModel.set(this.formDtoMapper.ToUpdateStockBikeModelFormData(this.bikeModel()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockBikeModelEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.bikeModelForm().reset({ ...this.INITIAL_MODEL });
  }
}
