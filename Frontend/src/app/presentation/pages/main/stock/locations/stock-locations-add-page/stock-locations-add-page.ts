import { Component, DestroyRef, inject, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockLocationAddDto } from '@appCore/dtos/stock/locations/stockLocationAddDto';
import { StockLocationAddPanel } from '@components/stock/locations/stock-location-add-panel/stock-location-add-panel';
import { StockLocationService } from '@infrastructure/services/stock/stock-location-service';

@Component({
  imports: [StockLocationAddPanel],
  selector: 'app-stock-locations-add-page',
  styleUrl: './stock-locations-add-page.scss',
  templateUrl: './stock-locations-add-page.html',
})
export class StockLocationsAddPage {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly locationService = inject(StockLocationService);

  protected readonly locationAddPanel = viewChild(StockLocationAddPanel);

  protected handleAddStockLocation(dto: StockLocationAddDto) {
    this.locationService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.locationAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.locationAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `A location named "${dto.name}" already exists !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockLocation() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
