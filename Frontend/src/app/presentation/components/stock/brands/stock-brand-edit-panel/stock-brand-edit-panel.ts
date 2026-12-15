import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockBrandUpdateDto } from '@appCore/dtos/stock/brands/stockBrandUpdateDto';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockBrand } from '@domain/Stock/stock-brand';
import { UpdateStockBrandFormData } from '@forms/models/stock/brands/updateStockBrandFormData';
import { stockBrandValidationSchema } from '@forms/validations/stock/stockBrandValidationSchema';
import { StockBrandFormDtoMapper } from '@mappers/stock/brands/stock-brand-form-dto-mapper';

// Presentational form : emits {id, UpdateDto}, the page calls the service.
@Component({
  imports: [FormTextInput, FormRoot],
  selector: 'app-stock-brand-edit-panel',
  styleUrl: './stock-brand-edit-panel.scss',
  templateUrl: './stock-brand-edit-panel.html',
})
export class StockBrandEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockBrandFormDtoMapper);

  public readonly brand = input.required<StockBrand>();
  public onUpdateStockBrandEvent = output<{ id: number; obj: StockBrandUpdateDto }>();
  public onCancelUpdateStockBrandEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  private readonly INITIAL_MODEL: UpdateStockBrandFormData = { name: '' };
  protected brandModel = signal<UpdateStockBrandFormData>({ ...this.INITIAL_MODEL });

  protected brandForm = form(
    this.brandModel,
    (schemaPath) => {
      apply(schemaPath, stockBrandValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockBrandEvent.emit({
            id: this.brand().id,
            obj: this.formDtoMapper.ToStockBrandUpdateDto(model().value()),
          });
        },
      },
    },
  );

  public ngOnInit(): void {
    this.brandModel.set(this.formDtoMapper.ToUpdateStockBrandFormData(this.brand()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockBrandEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.brandForm().reset({ ...this.INITIAL_MODEL });
  }
}
