import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockArticleUpdateDto } from '@appCore/dtos/stock/articles/stockArticleUpdateDto';
import { StockArticleFormFields } from '@components/stock/articles/stock-article-form-fields/stock-article-form-fields';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { UpdateStockArticleFormData } from '@forms/models/stock/articles/updateStockArticleFormData';
import { stockArticleValidationSchema } from '@forms/validations/stock/stockArticleValidationSchema';
import { DEFAULT_ERROR_MESSAGE } from '@infrastructure/utilities/api-error-utility';
import { StockArticleFormDtoMapper } from '@mappers/stock/articles/stock-article-form-dto-mapper';

// Presentational form : emits the DTO, the page calls the service.
// The fields themselves are in StockArticleFormFields (shared with the add panel).
@Component({
  imports: [StockArticleFormFields, FormRoot],
  selector: 'app-stock-article-edit-panel',
  styleUrl: './stock-article-edit-panel.scss',
  templateUrl: './stock-article-edit-panel.html',
})
export class StockArticleEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockArticleFormDtoMapper);

  public readonly article = input.required<StockArticle>();
  public readonly brands = input.required<StockBrand[]>();
  public readonly categories = input.required<StockCategory[]>();
  public readonly vatRates = input.required<StockVatRate[]>();

  public onUpdateStockArticleEvent = output<{ id: number; obj: StockArticleUpdateDto }>();
  public onCancelUpdateStockArticleEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  // Ids at 0 = nothing selected, prices at NaN = empty field (both refused by the validation).
  private readonly INITIAL_MODEL: UpdateStockArticleFormData = {
    name: '',
    brandId: 0,
    description: '',
    categoryId: 0,
    purchasePriceExclVat: NaN,
    salePriceInclVat: NaN,
    vatRateId: 0,
    availableQuantity: 0,
    minQuantity: 0,
    maxQuantity: null,
    ean: '',
  };
  protected articleModel = signal<UpdateStockArticleFormData>({ ...this.INITIAL_MODEL });

  protected articleForm = form(
    this.articleModel,
    (schemaPath) => {
      apply(schemaPath, stockArticleValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockArticleEvent.emit({
            id: this.article().id,
            obj: this.formDtoMapper.ToStockArticleUpdateDto(model().value()),
          });
        },
      },
    },
  );

  public ngOnInit(): void {
    this.articleModel.set(this.formDtoMapper.ToUpdateStockArticleFormData(this.article()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockArticleEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.articleForm().reset({ ...this.INITIAL_MODEL });
  }
}
