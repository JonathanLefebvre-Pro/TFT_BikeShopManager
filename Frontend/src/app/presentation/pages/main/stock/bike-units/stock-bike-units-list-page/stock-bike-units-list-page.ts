import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockBikeUnitsTable } from '@components/stock/bike-units/stock-bike-units-table/stock-bike-units-table';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';
import { STOCK_BIKE_UNIT_STATUSES } from '@forms/validations/stock/stockBikeUnitValidationSchema';
import { StockBikeUnitService } from '@infrastructure/services/stock/stock-bike-unit-service';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import {
  getStockBikeModelLabel,
  getStockBikeUnitStatusLabel,
} from '@infrastructure/utilities/stock-bike-unit-utility';
import { StockBikeUnitDtoMapper } from '@mappers/stock/bike-units/stock-bike-unit-dto-mapper';
import { StockBikeUnitReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';

// The API returns the whole list (no pagination, no keywords) :
// search, status / location filters and pagination are done client-side (server pagination planned later).
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockBikeUnitsTable, SearchInput, ConfirmDialog, RouterLink],
  selector: 'app-stock-bike-units-list-page',
  styleUrl: './stock-bike-units-list-page.scss',
  templateUrl: './stock-bike-units-list-page.html',
})
export class StockBikeUnitsListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly bikeUnitService = inject(StockBikeUnitService);
  private readonly bikeUnitDtoMapper = inject(StockBikeUnitDtoMapper);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);

  protected readonly pageSize: number = 10;

  private readonly bikeUnits = signal<StockBikeUnit[]>([]);
  protected readonly referenceData = signal<StockBikeUnitReferenceData>({ bikeModels: [], brands: [], locations: [] });
  protected readonly keywords = signal<string>('');
  // null = all statuses / all locations.
  protected readonly statusFilter = signal<string | null>(null);
  protected readonly locationFilter = signal<number | null>(null);
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // Bike unit waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly bikeUnitToDelete = signal<StockBikeUnit | null>(null);
  protected readonly deleteMessage = computed(
    () =>
      `Do you really want to delete the bike unit "${this.bikeUnitToDelete()?.serialNumber ?? ''}" ? This cannot be undone.`,
  );

  // id => label, the API only returns the ids.
  protected readonly bikeModelLabels = computed<ReadonlyMap<number, string>>(() => {
    const { bikeModels } = this.referenceData();
    return new Map(bikeModels.map((m) => [m.id, `${m.name} ${m.model}`]));
  });
  protected readonly bikeModelBrandNames = computed<ReadonlyMap<number, string>>(() => {
    const { bikeModels, brands } = this.referenceData();
    const brandNames = new Map(brands.map((b) => [b.id, b.name]));
    return new Map(bikeModels.map((m) => [m.id, brandNames.get(m.brandId) ?? '']));
  });
  protected readonly locationNames = computed<ReadonlyMap<number, string>>(
    () => new Map(this.referenceData().locations.map((l) => [l.id, l.name])),
  );
  protected readonly sortedLocations = computed(() =>
    [...this.referenceData().locations].sort((a, b) => a.name.localeCompare(b.name)),
  );

  // Status filter buttons, with the number of units of each status (all locations, no search).
  protected readonly statusFilters = computed(() =>
    STOCK_BIKE_UNIT_STATUSES.map((status) => ({
      status,
      label: getStockBikeUnitStatusLabel(status),
      count: this.bikeUnits().filter((u) => u.status === status).length,
    })),
  );

  // Search on the serial number or the bike model (brand + name + model), then status and location filters.
  private readonly filteredBikeUnits = computed(() => {
    const keywords = this.keywords().toLowerCase();
    const { bikeModels, brands } = this.referenceData();
    const searchLabels = new Map(bikeModels.map((m) => [m.id, getStockBikeModelLabel(m, brands).toLowerCase()]));
    return this.bikeUnits().filter(
      (u) =>
        (this.statusFilter() === null || u.status === this.statusFilter()) &&
        (this.locationFilter() === null || u.locationId === this.locationFilter()) &&
        (keywords === '' ||
          u.serialNumber.toLowerCase().includes(keywords) ||
          (searchLabels.get(u.bikeModelId) ?? '').includes(keywords)),
    );
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredBikeUnits().length / this.pageSize),
  );
  protected readonly pagedBikeUnits = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredBikeUnits().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.displayErrorMessage.set(false);
    forkJoin({
      bikeUnits: this.bikeUnitService.get(),
      referenceData: this.referenceDataLoader.loadBikeUnitReferenceData(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.referenceData.set(res.referenceData);
          this.bikeUnits.set(this.bikeUnitDtoMapper.ToStockBikeUnitEntities(res.bikeUnits));
        },
        error: (error) => {
          console.error(error);
          this.showError(getErrorMessage(error));
        },
      });
  }

  protected handleSearchStockBikeUnits(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockBikeUnits() {
    this.handleSearchStockBikeUnits('');
  }

  protected handleFilterStatus(status: string | null) {
    this.statusFilter.set(status);
    this.pageNumber.set(1);
  }
  protected handleFilterLocation(event: Event) {
    const value = (event.target as HTMLSelectElement).value;
    this.locationFilter.set(value === '' ? null : Number(value));
    this.pageNumber.set(1);
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockBikeUnit(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleDeleteStockBikeUnit(bikeUnit: StockBikeUnit) {
    this.bikeUnitToDelete.set(bikeUnit);
  }
  protected handleCancelDeleteStockBikeUnit() {
    this.bikeUnitToDelete.set(null);
  }
  protected handleConfirmDeleteStockBikeUnit() {
    const bikeUnit = this.bikeUnitToDelete();
    this.bikeUnitToDelete.set(null);
    if (bikeUnit === null) return;

    this.displayErrorMessage.set(false);
    this.bikeUnitService
      .delete(bikeUnit.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.getBikeUnits(),
        error: (error) => {
          console.error(error);
          this.showError(getDeleteErrorMessage(error, bikeUnit.serialNumber));
        },
      });
  }

  private getBikeUnits() {
    this.bikeUnitService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.bikeUnits.set(this.bikeUnitDtoMapper.ToStockBikeUnitEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.bikeUnits.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
