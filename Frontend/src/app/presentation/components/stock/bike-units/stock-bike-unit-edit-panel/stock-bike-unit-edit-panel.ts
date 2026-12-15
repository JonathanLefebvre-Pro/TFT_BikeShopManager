import { Component, computed, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockBikeUnitUpdateDto } from '@appCore/dtos/stock/bike-units/stockBikeUnitUpdateDto';
import { FormSelectInput } from '@components/shared/form-select-input/form-select-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockLocation } from '@domain/Stock/stock-location';
import { SelectOption } from '@forms/models/shared/selectOption';
import { UpdateStockBikeUnitFormData } from '@forms/models/stock/bike-units/updateStockBikeUnitFormData';
import {
  STOCK_BIKE_UNIT_STATUSES,
  stockBikeUnitValidationSchema,
} from '@forms/validations/stock/stockBikeUnitValidationSchema';
import { DEFAULT_ERROR_MESSAGE } from '@infrastructure/utilities/api-error-utility';
import {
  getStockBikeModelLabel,
  getStockBikeUnitStatusLabel,
} from '@infrastructure/utilities/stock-bike-unit-utility';
import { StockBikeUnitFormDtoMapper } from '@mappers/stock/bike-units/stock-bike-unit-form-dto-mapper';

// Presentational form : emits the DTO, the page calls the service.
@Component({
  imports: [FormTextInput, FormSelectInput, FormRoot],
  selector: 'app-stock-bike-unit-edit-panel',
  styleUrl: './stock-bike-unit-edit-panel.scss',
  templateUrl: './stock-bike-unit-edit-panel.html',
})
export class StockBikeUnitEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockBikeUnitFormDtoMapper);

  public readonly bikeUnit = input.required<StockBikeUnit>();
  public readonly bikeModels = input.required<StockBikeModel[]>();
  public readonly brands = input.required<StockBrand[]>();
  public readonly locations = input.required<StockLocation[]>();

  public onUpdateStockBikeUnitEvent = output<{ id: number; obj: StockBikeUnitUpdateDto }>();
  public onCancelUpdateStockBikeUnitEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  // Required ids : 0 = nothing selected, refused by stockRequiredIdValidationSchema.
  protected readonly emptyBikeModelOption: SelectOption<number> = { value: 0, label: '-- Select a bike model --' };
  protected readonly emptyLocationOption: SelectOption<number> = { value: 0, label: '-- Select a location --' };

  // Active models only, plus the current model of the unit (even if it was disabled since).
  protected readonly bikeModelOptions = computed<SelectOption<number>[]>(() =>
    this.bikeModels()
      .filter((m) => m.isActive || m.id === this.bikeUnit().bikeModelId)
      .map((m) => ({
        value: m.id,
        label: getStockBikeModelLabel(m, this.brands()) + (m.isActive ? '' : ' (inactive)'),
      }))
      .sort((a, b) => a.label.localeCompare(b.label)),
  );

  protected readonly locationOptions = computed<SelectOption<number>[]>(() =>
    this.locations()
      .map((l) => ({ value: l.id, label: l.name }))
      .sort((a, b) => a.label.localeCompare(b.label)),
  );

  protected readonly statusOptions: SelectOption<string>[] = STOCK_BIKE_UNIT_STATUSES.map((s) => ({
    value: s,
    label: getStockBikeUnitStatusLabel(s),
  }));

  // SQL : DF_BikeUnits_Status DEFAULT 'InStock'.
  private readonly INITIAL_MODEL: UpdateStockBikeUnitFormData = {
    bikeModelId: 0,
    serialNumber: '',
    locationId: 0,
    status: 'InStock',
  };
  protected bikeUnitModel = signal<UpdateStockBikeUnitFormData>({ ...this.INITIAL_MODEL });

  protected bikeUnitForm = form(
    this.bikeUnitModel,
    (schemaPath) => {
      apply(schemaPath, stockBikeUnitValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockBikeUnitEvent.emit({
            id: this.bikeUnit().id,
            obj: this.formDtoMapper.ToStockBikeUnitUpdateDto(model().value()),
          });
        },
      },
    },
  );

  public ngOnInit(): void {
    this.bikeUnitModel.set(this.formDtoMapper.ToUpdateStockBikeUnitFormData(this.bikeUnit()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockBikeUnitEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.bikeUnitForm().reset({ ...this.INITIAL_MODEL });
  }
}
