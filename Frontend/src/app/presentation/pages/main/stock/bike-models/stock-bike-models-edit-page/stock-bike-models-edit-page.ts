import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { StockBikeModelUpdateDto } from '@appCore/dtos/stock/bike-models/stockBikeModelUpdateDto';
import { StockBikeModelEditPanel } from '@components/stock/bike-models/stock-bike-model-edit-panel/stock-bike-model-edit-panel';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBikeModelService } from '@infrastructure/services/stock/stock-bike-model-service';
import { getEanAlreadyExistsMessage, getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockBikeModelDtoMapper } from '@mappers/stock/bike-models/stock-bike-model-dto-mapper';
import { StockProductReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';

@Component({
  imports: [StockBikeModelEditPanel],
  selector: 'app-stock-bike-models-edit-page',
  styleUrl: './stock-bike-models-edit-page.scss',
  templateUrl: './stock-bike-models-edit-page.html',
})
export class StockBikeModelsEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly bikeModelService = inject(StockBikeModelService);
  private readonly bikeModelDtoMapper = inject(StockBikeModelDtoMapper);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);

  protected readonly bikeModelEditPanel = viewChild(StockBikeModelEditPanel);
  protected readonly editedBikeModel = signal<StockBikeModel | null>(null);
  protected readonly referenceData = signal<StockProductReferenceData | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      forkJoin({
        bikeModel: this.bikeModelService.getById(id),
        referenceData: this.referenceDataLoader.loadProductReferenceData(),
      })
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => {
            this.referenceData.set(res.referenceData);
            this.editedBikeModel.set(this.bikeModelDtoMapper.ToStockBikeModelEntity(res.bikeModel));
          },
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockBikeModel(event: { id: number; obj: StockBikeModelUpdateDto }) {
    this.bikeModelService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.bikeModelEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? getEanAlreadyExistsMessage('bike model', event.obj.ean)
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockBikeModel() {
    this.exitEdit();
  }

  private exitEdit() {
    this.bikeModelEditPanel()?.handleFormReset();
    this.editedBikeModel.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
