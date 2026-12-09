import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockLocationUpdateDto } from '@appCore/dtos/stock/locations/stockLocationUpdateDto';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockLocation } from '@domain/Stock/stock-location';
import { UpdateStockLocationFormData } from '@forms/models/stock/locations/updateStockLocationFormData';
import { stockLocationValidationSchema } from '@forms/validations/stock/stockLocationValidationSchema';
import { StockLocationFormDtoMapper } from '@mappers/stock/locations/stock-location-form-dto-mapper';

// Presentational form : emits {id, UpdateDto}, the page calls the service.
@Component({
  imports: [FormTextInput, FormRoot],
  selector: 'app-stock-location-edit-panel',
  styleUrl: './stock-location-edit-panel.scss',
  templateUrl: './stock-location-edit-panel.html',
})
export class StockLocationEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockLocationFormDtoMapper);

  public readonly location = input.required<StockLocation>();
  public onUpdateStockLocationEvent = output<{ id: number; obj: StockLocationUpdateDto }>();
  public onCancelUpdateStockLocationEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  private readonly INITIAL_MODEL: UpdateStockLocationFormData = { name: '' };
  protected locationModel = signal<UpdateStockLocationFormData>({ ...this.INITIAL_MODEL });

  protected locationForm = form(
    this.locationModel,
    (schemaPath) => {
      apply(schemaPath, stockLocationValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockLocationEvent.emit({
            id: this.location().id,
            obj: this.formDtoMapper.ToStockLocationUpdateDto(model().value()),
          });
        },
      },
    },
  );

  public ngOnInit(): void {
    this.locationModel.set(this.formDtoMapper.ToUpdateStockLocationFormData(this.location()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockLocationEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.locationForm().reset({ ...this.INITIAL_MODEL });
  }
}
