import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockLocationsTable } from '@components/stock/locations/stock-locations-table/stock-locations-table';
import { StockLocation } from '@domain/Stock/stock-location';
import { StockLocationService } from '@infrastructure/services/stock/stock-location-service';
import { StockLocationDtoMapper } from '@mappers/stock/locations/stock-location-dto-mapper';

// The API returns the whole list (no pagination, no keywords) :
// search and pagination are done client-side.
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockLocationsTable, SearchInput, ConfirmDialog, RouterLink],
  selector: 'app-stock-locations-list-page',
  styleUrl: './stock-locations-list-page.scss',
  templateUrl: './stock-locations-list-page.html',
})
export class StockLocationsListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly locationService = inject(StockLocationService);
  private readonly locationDtoMapper = inject(StockLocationDtoMapper);

  protected readonly pageSize: number = 10;

  private readonly locations = signal<StockLocation[]>([]);
  protected readonly keywords = signal<string>('');
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // Location waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly locationToDelete = signal<StockLocation | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the location "${this.locationToDelete()?.name ?? ''}" ? This cannot be undone.`,
  );

  private readonly filteredLocations = computed(() => {
    const keywords = this.keywords().toLowerCase();
    return keywords === ''
      ? this.locations()
      : this.locations().filter((l) => l.name.toLowerCase().includes(keywords));
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredLocations().length / this.pageSize),
  );
  protected readonly pagedLocations = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredLocations().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.getLocations();
  }

  protected handleSearchStockLocations(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockLocations() {
    this.handleSearchStockLocations('');
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockLocation(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleDeleteStockLocation(location: StockLocation) {
    this.locationToDelete.set(location);
  }

  protected handleCancelDeleteStockLocation() {
    this.locationToDelete.set(null);
  }

  protected handleConfirmDeleteStockLocation() {
    const location = this.locationToDelete();
    this.locationToDelete.set(null);
    if (location === null) return;

    this.locationService
      .delete(location.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.getLocations(),
        error: (error) => {
          console.error(error);
          this.showError(getDeleteErrorMessage(error, location.name));
        },
      });
  }

  private getLocations() {
    this.displayErrorMessage.set(false);
    this.locationService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.locations.set(this.locationDtoMapper.ToStockLocationEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.locations.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
