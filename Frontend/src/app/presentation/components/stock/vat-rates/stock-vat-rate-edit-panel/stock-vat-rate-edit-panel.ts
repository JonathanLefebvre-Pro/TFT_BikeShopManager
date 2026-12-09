import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockVatRateUpdateDto } from '@appCore/dtos/stock/vat-rates/stockVatRateUpdateDto';
import { FormNumberInput } from '@components/shared/form-number-input/form-number-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { UpdateStockVatRateFormData } from '@forms/models/stock/vat-rates/updateStockVatRateFormData';
import { stockVatRateValidationSchema } from '@forms/validations/stock/stockVatRateValidationSchema';
import { StockVatRateFormDtoMapper } from '@mappers/stock/vat-rates/stock-vat-rate-form-dto-mapper';

// Presentational form : emits {id, UpdateDto}, the page calls the service.
@Component({
  imports: [FormTextInput, FormNumberInput, FormRoot],
  selector: 'app-stock-vat-rate-edit-panel',
  styleUrl: './stock-vat-rate-edit-panel.scss',
  templateUrl: './stock-vat-rate-edit-panel.html',
})
export class StockVatRateEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockVatRateFormDtoMapper);

  public readonly vatRate = input.required<StockVatRate>();
  public onUpdateStockVatRateEvent = output<{ id: number; obj: StockVatRateUpdateDto }>();
  public onCancelUpdateStockVatRateEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  private readonly INITIAL_MODEL: UpdateStockVatRateFormData = { label: '', rate: NaN };
  protected vatRateModel = signal<UpdateStockVatRateFormData>({ ...this.INITIAL_MODEL });

  protected vatRateForm = form(
    this.vatRateModel,
    (schemaPath) => {
      apply(schemaPath, stockVatRateValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockVatRateEvent.emit({
            id: this.vatRate().id,
            obj: this.formDtoMapper.ToStockVatRateUpdateDto(model().value()),
          });
        },
      },
    },
  );

  public ngOnInit(): void {
    this.vatRateModel.set(this.formDtoMapper.ToUpdateStockVatRateFormData(this.vatRate()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockVatRateEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.vatRateForm().reset({ ...this.INITIAL_MODEL });
  }
}
