import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockBrandsTable } from '@components/stock/brands/stock-brands-table/stock-brands-table';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockBrandService } from '@infrastructure/services/stock/stock-brand-service';
import { StockBrandDtoMapper } from '@mappers/stock/brands/stock-brand-dto-mapper';

// The API returns the whole list (no pagination, no keywords) :
// search and pagination are done client-side.
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockBrandsTable, SearchInput, ConfirmDialog, RouterLink],
  selector: 'app-stock-brands-list-page',
  styleUrl: './stock-brands-list-page.scss',
  templateUrl: './stock-brands-list-page.html',
})
export class StockBrandsListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly brandService = inject(StockBrandService);
  private readonly brandDtoMapper = inject(StockBrandDtoMapper);

  protected readonly pageSize: number = 10;

  private readonly brands = signal<StockBrand[]>([]);
  protected readonly keywords = signal<string>('');
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // Brand waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly brandToDelete = signal<StockBrand | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the brand "${this.brandToDelete()?.name ?? ''}" ? This cannot be undone.`,
  );

  private readonly filteredBrands = computed(() => {
    const keywords = this.keywords().toLowerCase();
    return keywords === ''
      ? this.brands()
      : this.brands().filter((b) => b.name.toLowerCase().includes(keywords));
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredBrands().length / this.pageSize),
  );
  protected readonly pagedBrands = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredBrands().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.getBrands();
  }

  protected handleSearchStockBrands(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockBrands() {
    this.handleSearchStockBrands('');
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockBrand(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleDeleteStockBrand(brand: StockBrand) {
    this.brandToDelete.set(brand);
  }

  protected handleCancelDeleteStockBrand() {
    this.brandToDelete.set(null);
  }

  protected handleConfirmDeleteStockBrand() {
    const brand = this.brandToDelete();
    this.brandToDelete.set(null);
    if (brand === null) return;

    this.brandService
      .delete(brand.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.getBrands(),
        error: (error) => {
          console.error(error);
          this.showError(getDeleteErrorMessage(error, brand.name));
        },
      });
  }

  private getBrands() {
    this.displayErrorMessage.set(false);
    this.brandService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.brands.set(this.brandDtoMapper.ToStockBrandEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.brands.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
