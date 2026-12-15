import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockVatRateUpdateDto } from '@appCore/dtos/stock/vat-rates/stockVatRateUpdateDto';
import { StockVatRateEditPanel } from '@components/stock/vat-rates/stock-vat-rate-edit-panel/stock-vat-rate-edit-panel';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockVatRateService } from '@infrastructure/services/stock/stock-vat-rate-service';
import { StockVatRateDtoMapper } from '@mappers/stock/vat-rates/stock-vat-rate-dto-mapper';

@Component({
  imports: [StockVatRateEditPanel],
  selector: 'app-stock-vat-rates-edit-page',
  styleUrl: './stock-vat-rates-edit-page.scss',
  templateUrl: './stock-vat-rates-edit-page.html',
})
export class StockVatRatesEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly vatRateService = inject(StockVatRateService);
  private readonly vatRateDtoMapper = inject(StockVatRateDtoMapper);

  protected readonly vatRateEditPanel = viewChild(StockVatRateEditPanel);
  protected readonly editedVatRate = signal<StockVatRate | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      this.vatRateService
        .getById(id)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => this.editedVatRate.set(this.vatRateDtoMapper.ToStockVatRateEntity(res)),
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockVatRate(event: { id: number; obj: StockVatRateUpdateDto }) {
    this.vatRateService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.vatRateEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `Another VAT rate is already named "${event.obj.label}" !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockVatRate() {
    this.exitEdit();
  }

  private exitEdit() {
    this.vatRateEditPanel()?.handleFormReset();
    this.editedVatRate.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
