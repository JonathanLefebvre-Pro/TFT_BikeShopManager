import { Component, computed, effect, inject, input, OnInit, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockCategoryUpdateDto } from '@appCore/dtos/stock/categories/stockCategoryUpdateDto';
import { FormSelectInput } from '@components/shared/form-select-input/form-select-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockCategory } from '@domain/Stock/stock-category';
import { UpdateStockCategoryFormData } from '@forms/models/stock/categories/updateStockCategoryFormData';
import { SelectOption } from '@forms/models/shared/selectOption';
import {
  STOCK_CATEGORY_DOMAINS,
  stockCategoryValidationSchema,
} from '@forms/validations/stock/stockCategoryValidationSchema';
import { DEFAULT_ERROR_MESSAGE } from '@infrastructure/utilities/api-error-utility';
import {
  getStockCategoryPath,
  getStockCategorySubtreeIds,
} from '@infrastructure/utilities/stock-category-utility';
import { StockCategoryFormDtoMapper } from '@mappers/stock/categories/stock-category-form-dto-mapper';

// Presentational form : emits the DTO, the page calls the service.
// The parent list only offers categories of the selected domain, minus the edited category and its
// descendants (the API refuses another domain, the category itself and cycles).
@Component({
  imports: [FormTextInput, FormSelectInput, FormRoot],
  selector: 'app-stock-category-edit-panel',
  styleUrl: './stock-category-edit-panel.scss',
  templateUrl: './stock-category-edit-panel.html',
})
export class StockCategoryEditPanel implements OnInit {
  private readonly formDtoMapper = inject(StockCategoryFormDtoMapper);

  public readonly category = input.required<StockCategory>();
  // All the categories, used to fill the parent list.
  public readonly categories = input.required<StockCategory[]>();
  public onUpdateStockCategoryEvent = output<{ id: number; obj: StockCategoryUpdateDto }>();
  public onCancelUpdateStockCategoryEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  protected readonly domainOptions: SelectOption<string>[] = STOCK_CATEGORY_DOMAINS.map((d) => ({ value: d, label: d }));
  protected readonly emptyDomainOption: SelectOption<string> = { value: '', label: '-- Select a domain --' };
  protected readonly emptyParentOption: SelectOption<number | null> = { value: null, label: 'None' };

  private readonly INITIAL_MODEL: UpdateStockCategoryFormData = {
    name: '',
    description: '',
    parentCategoryId: null,
    domain: '',
  };
  protected categoryModel = signal<UpdateStockCategoryFormData>({ ...this.INITIAL_MODEL });

  protected categoryForm = form(
    this.categoryModel,
    (schemaPath) => {
      apply(schemaPath, stockCategoryValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onUpdateStockCategoryEvent.emit({
            id: this.category().id,
            obj: this.formDtoMapper.ToStockCategoryUpdateDto(model().value()),
          });
        },
      },
    },
  );

  protected readonly parentOptions = computed<SelectOption<number | null>[]>(() => {
    const domain = this.categoryModel().domain.toLowerCase();
    if (domain === '') return [];
    const excludedIds = getStockCategorySubtreeIds(this.category().id, this.categories());
    return this.categories()
      .filter((c) => c.domain.toLowerCase() === domain && !excludedIds.has(c.id))
      .map((c) => ({ value: c.id, label: getStockCategoryPath(c, this.categories()) }))
      .sort((a, b) => a.label.localeCompare(b.label));
  });

  constructor() {
    // The domain changed and the selected parent is not in the new list anymore : back to "None".
    effect(() => {
      const parentId = this.categoryModel().parentCategoryId;
      if (parentId !== null && !this.parentOptions().some((o) => o.value === parentId))
        this.categoryForm.parentCategoryId().value.set(null);
    });
  }

  public ngOnInit(): void {
    this.categoryModel.set(this.formDtoMapper.ToUpdateStockCategoryFormData(this.category()));
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelUpdateStockCategoryEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.categoryForm().reset({ ...this.INITIAL_MODEL });
  }
}
