import { Component, inject, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockBrandAddDto } from '@appCore/dtos/stock/brands/stockBrandAddDto';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { AddStockBrandFormData } from '@forms/models/stock/brands/addStockBrandFormData';
import { stockBrandValidationSchema } from '@forms/validations/stock/stockBrandValidationSchema';
import { StockBrandFormDtoMapper } from '@mappers/stock/brands/stock-brand-form-dto-mapper';

// Presentational form : emits the AddDto, the page calls the service.
@Component({
  imports: [FormTextInput, FormRoot],
  selector: 'app-stock-brand-add-panel',
  styleUrl: './stock-brand-add-panel.scss',
  templateUrl: './stock-brand-add-panel.html',
})
export class StockBrandAddPanel {
  private readonly formDtoMapper = inject(StockBrandFormDtoMapper);

  public onAddStockBrandEvent = output<StockBrandAddDto>();
  public onCancelAddStockBrandEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  private readonly INITIAL_MODEL: AddStockBrandFormData = { name: '' };
  protected brandModel = signal<AddStockBrandFormData>({ ...this.INITIAL_MODEL });

  protected brandForm = form(
    this.brandModel,
    (schemaPath) => {
      apply(schemaPath, stockBrandValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onAddStockBrandEvent.emit(this.formDtoMapper.ToStockBrandAddDto(model().value()));
        },
      },
    },
  );

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelAddStockBrandEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.brandForm().reset({ ...this.INITIAL_MODEL });
  }
}
