import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { StockBikeModelAddDto } from '@appCore/dtos/stock/bike-models/stockBikeModelAddDto';
import { StockBikeModelAddPanel } from '@components/stock/bike-models/stock-bike-model-add-panel/stock-bike-model-add-panel';
import { StockBikeModelService } from '@infrastructure/services/stock/stock-bike-model-service';
import { getEanAlreadyExistsMessage, getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockProductReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';

@Component({
  imports: [StockBikeModelAddPanel],
  selector: 'app-stock-bike-models-add-page',
  styleUrl: './stock-bike-models-add-page.scss',
  templateUrl: './stock-bike-models-add-page.html',
})
export class StockBikeModelsAddPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly bikeModelService = inject(StockBikeModelService);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);

  protected readonly bikeModelAddPanel = viewChild(StockBikeModelAddPanel);
  // Brands, categories and VAT rates for the select lists (null while loading).
  protected readonly referenceData = signal<StockProductReferenceData | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.referenceDataLoader
      .loadProductReferenceData()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.referenceData.set(res),
        error: (error) => {
          console.error(error);
          this.loadingError.set(true);
        },
      });
  }

  protected handleAddStockBikeModel(dto: StockBikeModelAddDto) {
    this.bikeModelService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.bikeModelAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.bikeModelAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? getEanAlreadyExistsMessage('bike model', dto.ean)
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockBikeModel() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
