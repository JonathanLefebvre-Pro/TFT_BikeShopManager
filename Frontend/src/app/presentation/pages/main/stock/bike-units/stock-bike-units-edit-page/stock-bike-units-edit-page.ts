import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { StockBikeUnitUpdateDto } from '@appCore/dtos/stock/bike-units/stockBikeUnitUpdateDto';
import { StockBikeUnitEditPanel } from '@components/stock/bike-units/stock-bike-unit-edit-panel/stock-bike-unit-edit-panel';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';
import { StockBikeUnitService } from '@infrastructure/services/stock/stock-bike-unit-service';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockBikeUnitDtoMapper } from '@mappers/stock/bike-units/stock-bike-unit-dto-mapper';
import { StockBikeUnitReferentials, StockReferentialsLoader } from '@pages/main/stock/stock-referentials-loader';

// SQL : UQ_BikeUnits_SerialNumber, the serial number is unique among all the bike units.
const serialNumberAlreadyExistsMessage = (serialNumber: string) =>
  `The serial number "${serialNumber}" is already used by another bike unit !`;

@Component({
  imports: [StockBikeUnitEditPanel],
  selector: 'app-stock-bike-units-edit-page',
  styleUrl: './stock-bike-units-edit-page.scss',
  templateUrl: './stock-bike-units-edit-page.html',
})
export class StockBikeUnitsEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly bikeUnitService = inject(StockBikeUnitService);
  private readonly bikeUnitDtoMapper = inject(StockBikeUnitDtoMapper);
  private readonly referentialsLoader = inject(StockReferentialsLoader);

  protected readonly bikeUnitEditPanel = viewChild(StockBikeUnitEditPanel);
  protected readonly editedBikeUnit = signal<StockBikeUnit | null>(null);
  protected readonly referentials = signal<StockBikeUnitReferentials | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      forkJoin({
        bikeUnit: this.bikeUnitService.getById(id),
        referentials: this.referentialsLoader.loadBikeUnitReferentials(),
      })
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => {
            this.referentials.set(res.referentials);
            this.editedBikeUnit.set(this.bikeUnitDtoMapper.ToStockBikeUnitEntity(res.bikeUnit));
          },
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockBikeUnit(event: { id: number; obj: StockBikeUnitUpdateDto }) {
    this.bikeUnitService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.bikeUnitEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? serialNumberAlreadyExistsMessage(event.obj.serialNumber)
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockBikeUnit() {
    this.exitEdit();
  }

  private exitEdit() {
    this.bikeUnitEditPanel()?.handleFormReset();
    this.editedBikeUnit.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
