import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockCategoriesTable } from '@components/stock/categories/stock-categories-table/stock-categories-table';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockCategoryService } from '@infrastructure/services/stock/stock-category-service';
import { getStockCategoryPath } from '@infrastructure/utilities/stock-category-utility';
import { StockCategoryDtoMapper } from '@mappers/stock/categories/stock-category-dto-mapper';

// The API returns the whole list (no pagination, no keywords) :
// search and pagination are done client-side.
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockCategoriesTable, SearchInput, ConfirmDialog, RouterLink],
  selector: 'app-stock-categories-list-page',
  styleUrl: './stock-categories-list-page.scss',
  templateUrl: './stock-categories-list-page.html',
})
export class StockCategoriesListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly categoryService = inject(StockCategoryService);
  private readonly categoryDtoMapper = inject(StockCategoryDtoMapper);

  protected readonly pageSize: number = 10;

  private readonly categories = signal<StockCategory[]>([]);
  protected readonly keywords = signal<string>('');
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // Category waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly categoryToDelete = signal<StockCategory | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the category "${this.categoryToDelete()?.name ?? ''}" ? This cannot be undone.`,
  );

  // id => full path ("Components > Brakes") : parent column of the table.
  protected readonly categoryPaths = computed<ReadonlyMap<number, string>>(
    () => new Map(this.categories().map((c) => [c.id, getStockCategoryPath(c, this.categories())])),
  );

  // parent id => number of direct sub-categories : the delete button of a parent is disabled.
  protected readonly childrenCounts = computed<ReadonlyMap<number, number>>(() => {
    const counts = new Map<number, number>();
    for (const c of this.categories())
      if (c.parentCategoryId !== null) counts.set(c.parentCategoryId, (counts.get(c.parentCategoryId) ?? 0) + 1);
    return counts;
  });

  private readonly filteredCategories = computed(() => {
    const keywords = this.keywords().toLowerCase();
    return keywords === ''
      ? this.categories()
      : this.categories().filter((c) => c.name.toLowerCase().includes(keywords));
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredCategories().length / this.pageSize),
  );
  protected readonly pagedCategories = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredCategories().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.getCategories();
  }

  protected handleSearchStockCategories(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockCategories() {
    this.handleSearchStockCategories('');
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockCategory(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleDeleteStockCategory(category: StockCategory) {
    this.categoryToDelete.set(category);
  }

  protected handleCancelDeleteStockCategory() {
    this.categoryToDelete.set(null);
  }

  protected handleConfirmDeleteStockCategory() {
    const category = this.categoryToDelete();
    this.categoryToDelete.set(null);
    if (category === null) return;

    this.categoryService
      .delete(category.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.getCategories(),
        error: (error) => {
          console.error(error);
          this.showError(getDeleteErrorMessage(error, category.name));
        },
      });
  }

  private getCategories() {
    this.displayErrorMessage.set(false);
    this.categoryService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.categories.set(this.categoryDtoMapper.ToStockCategoryEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.categories.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
