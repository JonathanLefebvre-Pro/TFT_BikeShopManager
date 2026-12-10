import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { StockCategoryAddDto } from '@appCore/dtos/stock/categories/stockCategoryAddDto';
import { FormSelectInput } from '@components/shared/form-select-input/form-select-input';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockCategory } from '@domain/Stock/stock-category';
import { AddStockCategoryFormData } from '@forms/models/stock/categories/addStockCategoryFormData';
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
// The parent list only offers categories of the selected domain (the API refuses another domain).
@Component({
  imports: [FormTextInput, FormSelectInput, FormRoot],
  selector: 'app-stock-category-add-panel',
  styleUrl: './stock-category-add-panel.scss',
  templateUrl: './stock-category-add-panel.html',
})
export class StockCategoryAddPanel {
  private readonly formDtoMapper = inject(StockCategoryFormDtoMapper);

  // All the categories, used to fill the parent list.
  public readonly categories = input.required<StockCategory[]>();
  public onAddStockCategoryEvent = output<StockCategoryAddDto>();
  public onCancelAddStockCategoryEvent = output();

  protected readonly errorMessage = signal<string>(DEFAULT_ERROR_MESSAGE);
  protected readonly displayErrorMessage = signal<boolean>(false);

  protected readonly domainOptions: SelectOption<string>[] = STOCK_CATEGORY_DOMAINS.map((d) => ({ value: d, label: d }));
  protected readonly emptyDomainOption: SelectOption<string> = { value: '', label: '-- Select a domain --' };
  protected readonly emptyParentOption: SelectOption<number | null> = { value: null, label: 'None' };

  private readonly INITIAL_MODEL: AddStockCategoryFormData = {
    name: '',
    description: '',
    parentCategoryId: null,
    domain: '',
  };
  protected categoryModel = signal<AddStockCategoryFormData>({ ...this.INITIAL_MODEL });

  protected categoryForm = form(
    this.categoryModel,
    (schemaPath) => {
      apply(schemaPath, stockCategoryValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onAddStockCategoryEvent.emit(this.formDtoMapper.ToStockCategoryAddDto(model().value()));
        },
      },
    },
  );

  protected readonly parentOptions = computed<SelectOption<number | null>[]>(() => {
    const domain = this.categoryModel().domain.toLowerCase();
    if (domain === '') return [];
    const excludedIds = new Set<number>();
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

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelAddStockCategoryEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }

  public handleFormReset() {
    this.categoryForm().reset({ ...this.INITIAL_MODEL });
  }
}
