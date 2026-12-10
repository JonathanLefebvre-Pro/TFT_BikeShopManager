import { Component, computed, inject, input, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockBikeUnitAddDto } from '@appCore/dtos/stock/bike-units/stockBikeUnitAddDto';
import { FormSelectInput } from '@components/shared/form-select-input/form-select-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockLocation } from '@domain/Stock/stock-location';
import { SelectOption } from '@forms/models/shared/selectOption';
import { AddStockBikeUnitFormData } from '@forms/models/stock/bike-units/addStockBikeUnitFormData';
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
  selector: 'app-stock-bike-unit-add-panel',
  styleUrl: './stock-bike-unit-add-panel.scss',
  templateUrl: './stock-bike-unit-add-panel.html',
})
export class StockBikeUnitAddPanel {
  private readonly formDtoMapper = inject(StockBikeUnitFormDtoMapper);

  public readonly bikeModels = input.required<StockBikeModel[]>();
  public readonly brands = input.required<StockBrand[]>();
  public readonly locations = input.required<StockLocation[]>();

  public onAddStockBikeUnitEvent = output<StockBikeUnitAddDto>();
  public onCancelAddStockBikeUnitEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  // Required ids : 0 = nothing selected, refused by stockRequiredIdValidationSchema.
  protected readonly emptyBikeModelOption: SelectOption<number> = { value: 0, label: '-- Select a bike model --' };
  protected readonly emptyLocationOption: SelectOption<number> = { value: 0, label: '-- Select a location --' };

  // Active models only : a new unit cannot be created for a disabled model.
  protected readonly bikeModelOptions = computed<SelectOption<number>[]>(() =>
    this.bikeModels()
      .filter((m) => m.isActive)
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
  private readonly INITIAL_MODEL: AddStockBikeUnitFormData = {
    bikeModelId: 0,
    serialNumber: '',
    locationId: 0,
    status: 'InStock',
  };
  protected bikeUnitModel = signal<AddStockBikeUnitFormData>({ ...this.INITIAL_MODEL });

  protected bikeUnitForm = form(
    this.bikeUnitModel,
    (schemaPath) => {
      apply(schemaPath, stockBikeUnitValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onAddStockBikeUnitEvent.emit(this.formDtoMapper.ToStockBikeUnitAddDto(model().value()));
        },
      },
    },
  );

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelAddStockBikeUnitEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.bikeUnitForm().reset({ ...this.INITIAL_MODEL });
  }
}
