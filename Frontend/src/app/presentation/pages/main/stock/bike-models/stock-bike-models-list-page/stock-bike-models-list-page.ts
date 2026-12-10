import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin, Observable } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockBikeModelsTable } from '@components/stock/bike-models/stock-bike-models-table/stock-bike-models-table';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockBikeModelService } from '@infrastructure/services/stock/stock-bike-model-service';
import { StockBikeUnitService } from '@infrastructure/services/stock/stock-bike-unit-service';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { getStockCategoryPath } from '@infrastructure/utilities/stock-category-utility';
import { StockBikeModelDtoMapper } from '@mappers/stock/bike-models/stock-bike-model-dto-mapper';
import { StockBikeUnitDtoMapper } from '@mappers/stock/bike-units/stock-bike-unit-dto-mapper';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';
import { StockProductReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';
import { StockDisplaySettings } from '@pages/main/stock/stock-display-settings';
import { StockImage } from '@domain/Stock/stock-image';
import { StockImageService } from '@infrastructure/services/stock/stock-image-service';
import { StockImageDtoMapper } from '@mappers/stock/images/stock-image-dto-mapper';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matVisibility, matVisibilityOff } from '@ng-icons/material-icons/baseline';

// The API returns the whole list (no pagination, no keywords) :
// search and pagination are done client-side (server pagination planned later).
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockBikeModelsTable, SearchInput, ConfirmDialog, RouterLink, NgIcon],
  selector: 'app-stock-bike-models-list-page',
  styleUrl: './stock-bike-models-list-page.scss',
  templateUrl: './stock-bike-models-list-page.html',
  providers: [provideIcons({ matVisibility, matVisibilityOff })],
})
export class StockBikeModelsListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly bikeModelService = inject(StockBikeModelService);
  private readonly bikeModelDtoMapper = inject(StockBikeModelDtoMapper);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);
  protected readonly displaySettings = inject(StockDisplaySettings);
  private readonly bikeUnitService = inject(StockBikeUnitService);
  private readonly bikeUnitDtoMapper = inject(StockBikeUnitDtoMapper);

  private readonly imageService = inject(StockImageService);
  private readonly imageDtoMapper = inject(StockImageDtoMapper);

  protected readonly pageSize: number = 10;

  private readonly bikeModels = signal<StockBikeModel[]>([]);
  // All the images (API : no filter by owner), grouped per product for the details of the rows.
  private readonly images = signal<StockImage[]>([]);
  protected readonly imagesByBikeModel = computed<ReadonlyMap<number, StockImage[]>>(() => {
    const images = new Map<number, StockImage[]>();
    for (const image of this.images()) {
      if (image.bikeModelId === null) continue;
      images.set(image.bikeModelId, [...(images.get(image.bikeModelId) ?? []), image]);
    }
    return images;
  });
  // All the bike units, only to count them per model.
  private readonly bikeUnits = signal<StockBikeUnit[]>([]);
  private readonly referenceData = signal<StockProductReferenceData>({ brands: [], categories: [], vatRates: [] });
  protected readonly keywords = signal<string>('');
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // BikeModel waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly bikeModelToDelete = signal<StockBikeModel | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the bike model "${this.bikeModelToDelete()?.name ?? ''} ${this.bikeModelToDelete()?.model ?? ''}" ? This cannot be undone.`,
  );

  // id => label, the API only returns the ids.
  protected readonly brandNames = computed<ReadonlyMap<number, string>>(
    () => new Map(this.referenceData().brands.map((b) => [b.id, b.name])),
  );
  protected readonly categoryPaths = computed<ReadonlyMap<number, string>>(() => {
    const categories = this.referenceData().categories;
    return new Map(categories.map((c) => [c.id, getStockCategoryPath(c, categories)]));
  });
  protected readonly vatRates = computed<ReadonlyMap<number, StockVatRate>>(
    () => new Map(this.referenceData().vatRates.map((v) => [v.id, v])),
  );

  // bike model id => number of bike units : the delete button of a model with units is disabled.
  protected readonly unitsCounts = computed<ReadonlyMap<number, number>>(() => {
    const counts = new Map<number, number>();
    for (const unit of this.bikeUnits()) counts.set(unit.bikeModelId, (counts.get(unit.bikeModelId) ?? 0) + 1);
    return counts;
  });

  // Search on the name, the model or the EAN.
  private readonly filteredBikeModels = computed(() => {
    const keywords = this.keywords().toLowerCase();
    return keywords === ''
      ? this.bikeModels()
      : this.bikeModels().filter(
          (b) =>
            b.name.toLowerCase().includes(keywords) ||
            b.model.toLowerCase().includes(keywords) ||
            (b.ean ?? '').includes(keywords),
        );
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredBikeModels().length / this.pageSize),
  );
  protected readonly pagedBikeModels = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredBikeModels().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.displayErrorMessage.set(false);
    forkJoin({
      bikeModels: this.bikeModelService.get(),
      images: this.imageService.get(),
      bikeUnits: this.bikeUnitService.get(),
      referenceData: this.referenceDataLoader.loadProductReferenceData(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.referenceData.set(res.referenceData);
          this.images.set(this.imageDtoMapper.ToStockImageEntities(res.images));
          this.bikeUnits.set(this.bikeUnitDtoMapper.ToStockBikeUnitEntities(res.bikeUnits));
          this.bikeModels.set(this.bikeModelDtoMapper.ToStockBikeModelEntities(res.bikeModels));
        },
        error: (error) => {
          console.error(error);
          this.showError(getErrorMessage(error));
        },
      });
  }

  protected handleSearchStockBikeModels(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockBikeModels() {
    this.handleSearchStockBikeModels('');
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockBikeModel(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleEnableStockBikeModel(id: number) {
    this.runThenReload(this.bikeModelService.enable(id));
  }
  protected handleDisableStockBikeModel(id: number) {
    this.runThenReload(this.bikeModelService.disable(id));
  }

  protected handleDeleteStockBikeModel(bikeModel: StockBikeModel) {
    this.bikeModelToDelete.set(bikeModel);
  }
  protected handleCancelDeleteStockBikeModel() {
    this.bikeModelToDelete.set(null);
  }
  protected handleConfirmDeleteStockBikeModel() {
    const bikeModel = this.bikeModelToDelete();
    this.bikeModelToDelete.set(null);
    if (bikeModel === null) return;

    this.runThenReload(this.bikeModelService.delete(bikeModel.id), (error) =>
      getDeleteErrorMessage(error, bikeModel.name),
    );
  }

  // An image was added, updated or deleted in the details of a row.
  protected handleStockImagesChanged() {
    this.displayErrorMessage.set(false);
    this.imageService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.images.set(this.imageDtoMapper.ToStockImageEntities(res)),
        error: (error) => {
          console.error(error);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private runThenReload(
    request: Observable<HttpResponse<boolean>>,
    errorMessage: (error: unknown) => string = getErrorMessage,
  ) {
    this.displayErrorMessage.set(false);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.getBikeModels(),
      error: (error) => {
        console.error(error);
        this.showError(errorMessage(error));
      },
    });
  }

  private getBikeModels() {
    this.bikeModelService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.bikeModels.set(this.bikeModelDtoMapper.ToStockBikeModelEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.bikeModels.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
