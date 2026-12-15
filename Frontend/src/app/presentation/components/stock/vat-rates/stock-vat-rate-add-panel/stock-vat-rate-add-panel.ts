import { Component, inject, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockVatRateAddDto } from '@appCore/dtos/stock/vat-rates/stockVatRateAddDto';
import { FormNumberInput } from '@components/shared/form-number-input/form-number-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { AddStockVatRateFormData } from '@forms/models/stock/vat-rates/addStockVatRateFormData';
import { stockVatRateValidationSchema } from '@forms/validations/stock/stockVatRateValidationSchema';
import { StockVatRateFormDtoMapper } from '@mappers/stock/vat-rates/stock-vat-rate-form-dto-mapper';

// Presentational form : emits the AddDto, the page calls the service.
@Component({
  imports: [FormTextInput, FormNumberInput, FormRoot],
  selector: 'app-stock-vat-rate-add-panel',
  styleUrl: './stock-vat-rate-add-panel.scss',
  templateUrl: './stock-vat-rate-add-panel.html',
})
export class StockVatRateAddPanel {
  private readonly formDtoMapper = inject(StockVatRateFormDtoMapper);

  public onAddStockVatRateEvent = output<StockVatRateAddDto>();
  public onCancelAddStockVatRateEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  private readonly INITIAL_MODEL: AddStockVatRateFormData = { label: '', rate: NaN };
  protected vatRateModel = signal<AddStockVatRateFormData>({ ...this.INITIAL_MODEL });

  protected vatRateForm = form(
    this.vatRateModel,
    (schemaPath) => {
      apply(schemaPath, stockVatRateValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onAddStockVatRateEvent.emit(this.formDtoMapper.ToStockVatRateAddDto(model().value()));
        },
      },
    },
  );

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelAddStockVatRateEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.vatRateForm().reset({ ...this.INITIAL_MODEL });
  }
}
