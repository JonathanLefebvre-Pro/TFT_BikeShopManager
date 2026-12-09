import { Component, DestroyRef, inject, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockVatRateAddDto } from '@appCore/dtos/stock/vat-rates/stockVatRateAddDto';
import { StockVatRateAddPanel } from '@components/stock/vat-rates/stock-vat-rate-add-panel/stock-vat-rate-add-panel';
import { StockVatRateService } from '@infrastructure/services/stock/stock-vat-rate-service';

@Component({
  imports: [StockVatRateAddPanel],
  selector: 'app-stock-vat-rates-add-page',
  styleUrl: './stock-vat-rates-add-page.scss',
  templateUrl: './stock-vat-rates-add-page.html',
})
export class StockVatRatesAddPage {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly vatRateService = inject(StockVatRateService);

  protected readonly vatRateAddPanel = viewChild(StockVatRateAddPanel);

  protected handleAddStockVatRate(dto: StockVatRateAddDto) {
    this.vatRateService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.vatRateAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.vatRateAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `A VAT rate named "${dto.label}" already exists !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockVatRate() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
