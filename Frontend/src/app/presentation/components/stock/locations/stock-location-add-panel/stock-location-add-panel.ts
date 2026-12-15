import { Component, inject, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockLocationAddDto } from '@appCore/dtos/stock/locations/stockLocationAddDto';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { AddStockLocationFormData } from '@forms/models/stock/locations/addStockLocationFormData';
import { stockLocationValidationSchema } from '@forms/validations/stock/stockLocationValidationSchema';
import { StockLocationFormDtoMapper } from '@mappers/stock/locations/stock-location-form-dto-mapper';

// Presentational form : emits the AddDto, the page calls the service.
@Component({
  imports: [FormTextInput, FormRoot],
  selector: 'app-stock-location-add-panel',
  styleUrl: './stock-location-add-panel.scss',
  templateUrl: './stock-location-add-panel.html',
})
export class StockLocationAddPanel {
  private readonly formDtoMapper = inject(StockLocationFormDtoMapper);

  public onAddStockLocationEvent = output<StockLocationAddDto>();
  public onCancelAddStockLocationEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  private readonly INITIAL_MODEL: AddStockLocationFormData = { name: '' };
  protected locationModel = signal<AddStockLocationFormData>({ ...this.INITIAL_MODEL });

  protected locationForm = form(
    this.locationModel,
    (schemaPath) => {
      apply(schemaPath, stockLocationValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onAddStockLocationEvent.emit(this.formDtoMapper.ToStockLocationAddDto(model().value()));
        },
      },
    },
  );

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelAddStockLocationEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.locationForm().reset({ ...this.INITIAL_MODEL });
  }
}
