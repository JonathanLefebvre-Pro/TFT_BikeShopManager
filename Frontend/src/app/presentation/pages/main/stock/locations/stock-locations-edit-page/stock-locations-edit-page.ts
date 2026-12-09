import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockLocationUpdateDto } from '@appCore/dtos/stock/locations/stockLocationUpdateDto';
import { StockLocationEditPanel } from '@components/stock/locations/stock-location-edit-panel/stock-location-edit-panel';
import { StockLocation } from '@domain/Stock/stock-location';
import { StockLocationService } from '@infrastructure/services/stock/stock-location-service';
import { StockLocationDtoMapper } from '@mappers/stock/locations/stock-location-dto-mapper';

@Component({
  imports: [StockLocationEditPanel],
  selector: 'app-stock-locations-edit-page',
  styleUrl: './stock-locations-edit-page.scss',
  templateUrl: './stock-locations-edit-page.html',
})
export class StockLocationsEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly locationService = inject(StockLocationService);
  private readonly locationDtoMapper = inject(StockLocationDtoMapper);

  protected readonly locationEditPanel = viewChild(StockLocationEditPanel);
  protected readonly editedLocation = signal<StockLocation | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      this.locationService
        .getById(id)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => this.editedLocation.set(this.locationDtoMapper.ToStockLocationEntity(res)),
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockLocation(event: { id: number; obj: StockLocationUpdateDto }) {
    this.locationService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.locationEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `Another location is already named "${event.obj.name}" !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockLocation() {
    this.exitEdit();
  }

  private exitEdit() {
    this.locationEditPanel()?.handleFormReset();
    this.editedLocation.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
