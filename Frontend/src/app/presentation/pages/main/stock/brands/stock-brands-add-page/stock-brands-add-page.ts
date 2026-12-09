import { Component, DestroyRef, inject, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockBrandAddDto } from '@appCore/dtos/stock/brands/stockBrandAddDto';
import { StockBrandAddPanel } from '@components/stock/brands/stock-brand-add-panel/stock-brand-add-panel';
import { StockBrandService } from '@infrastructure/services/stock/stock-brand-service';

@Component({
  imports: [StockBrandAddPanel],
  selector: 'app-stock-brands-add-page',
  styleUrl: './stock-brands-add-page.scss',
  templateUrl: './stock-brands-add-page.html',
})
export class StockBrandsAddPage {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly brandService = inject(StockBrandService);

  protected readonly brandAddPanel = viewChild(StockBrandAddPanel);

  protected handleAddStockBrand(dto: StockBrandAddDto) {
    this.brandService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.brandAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.brandAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `A brand named "${dto.name}" already exists !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockBrand() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
