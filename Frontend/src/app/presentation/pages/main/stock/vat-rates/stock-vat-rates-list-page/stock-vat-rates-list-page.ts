import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockVatRatesTable } from '@components/stock/vat-rates/stock-vat-rates-table/stock-vat-rates-table';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockVatRateService } from '@infrastructure/services/stock/stock-vat-rate-service';
import { StockVatRateDtoMapper } from '@mappers/stock/vat-rates/stock-vat-rate-dto-mapper';

// The API returns the whole list (no pagination, no keywords) :
// search and pagination are done client-side.
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockVatRatesTable, SearchInput, ConfirmDialog, RouterLink],
  selector: 'app-stock-vat-rates-list-page',
  styleUrl: './stock-vat-rates-list-page.scss',
  templateUrl: './stock-vat-rates-list-page.html',
})
export class StockVatRatesListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly vatRateService = inject(StockVatRateService);
  private readonly vatRateDtoMapper = inject(StockVatRateDtoMapper);

  protected readonly pageSize: number = 10;

  private readonly vatRates = signal<StockVatRate[]>([]);
  protected readonly keywords = signal<string>('');
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // VatRate waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly vatRateToDelete = signal<StockVatRate | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the VAT rate "${this.vatRateToDelete()?.label ?? ''}" ? This cannot be undone.`,
  );

  private readonly filteredVatRates = computed(() => {
    const keywords = this.keywords().toLowerCase();
    return keywords === ''
      ? this.vatRates()
      : this.vatRates().filter((v) => v.label.toLowerCase().includes(keywords));
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredVatRates().length / this.pageSize),
  );
  protected readonly pagedVatRates = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredVatRates().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.getVatRates();
  }

  protected handleSearchStockVatRates(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockVatRates() {
    this.handleSearchStockVatRates('');
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockVatRate(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleDeleteStockVatRate(vatRate: StockVatRate) {
    this.vatRateToDelete.set(vatRate);
  }

  protected handleCancelDeleteStockVatRate() {
    this.vatRateToDelete.set(null);
  }

  protected handleConfirmDeleteStockVatRate() {
    const vatRate = this.vatRateToDelete();
    this.vatRateToDelete.set(null);
    if (vatRate === null) return;

    this.vatRateService
      .delete(vatRate.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.getVatRates(),
        error: (error) => {
          console.error(error);
          this.showError(getDeleteErrorMessage(error, vatRate.label));
        },
      });
  }

  private getVatRates() {
    this.displayErrorMessage.set(false);
    this.vatRateService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.vatRates.set(this.vatRateDtoMapper.ToStockVatRateEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.vatRates.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
