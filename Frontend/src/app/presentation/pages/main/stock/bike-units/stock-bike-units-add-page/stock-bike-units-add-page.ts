import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { StockBikeUnitAddDto } from '@appCore/dtos/stock/bike-units/stockBikeUnitAddDto';
import { StockBikeUnitAddPanel } from '@components/stock/bike-units/stock-bike-unit-add-panel/stock-bike-unit-add-panel';
import { StockBikeUnitService } from '@infrastructure/services/stock/stock-bike-unit-service';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockBikeUnitReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';

// SQL : UQ_BikeUnits_SerialNumber, the serial number is unique among all the bike units.
const serialNumberAlreadyExistsMessage = (serialNumber: string) =>
  `The serial number "${serialNumber}" is already used by another bike unit !`;

@Component({
  imports: [StockBikeUnitAddPanel],
  selector: 'app-stock-bike-units-add-page',
  styleUrl: './stock-bike-units-add-page.scss',
  templateUrl: './stock-bike-units-add-page.html',
})
export class StockBikeUnitsAddPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly bikeUnitService = inject(StockBikeUnitService);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);

  protected readonly bikeUnitAddPanel = viewChild(StockBikeUnitAddPanel);
  // Bike models (+ brands for their label) and locations for the select lists (null while loading).
  protected readonly referenceData = signal<StockBikeUnitReferenceData | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.referenceDataLoader
      .loadBikeUnitReferenceData()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.referenceData.set(res),
        error: (error) => {
          console.error(error);
          this.loadingError.set(true);
        },
      });
  }

  protected handleAddStockBikeUnit(dto: StockBikeUnitAddDto) {
    this.bikeUnitService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.bikeUnitAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.bikeUnitAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? serialNumberAlreadyExistsMessage(dto.serialNumber)
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockBikeUnit() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
