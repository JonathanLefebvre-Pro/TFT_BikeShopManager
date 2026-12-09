import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockBrandUpdateDto } from '@appCore/dtos/stock/brands/stockBrandUpdateDto';
import { StockBrandEditPanel } from '@components/stock/brands/stock-brand-edit-panel/stock-brand-edit-panel';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockBrandService } from '@infrastructure/services/stock/stock-brand-service';
import { StockBrandDtoMapper } from '@mappers/stock/brands/stock-brand-dto-mapper';

@Component({
  imports: [StockBrandEditPanel],
  selector: 'app-stock-brands-edit-page',
  styleUrl: './stock-brands-edit-page.scss',
  templateUrl: './stock-brands-edit-page.html',
})
export class StockBrandsEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly brandService = inject(StockBrandService);
  private readonly brandDtoMapper = inject(StockBrandDtoMapper);

  protected readonly brandEditPanel = viewChild(StockBrandEditPanel);
  protected readonly editedBrand = signal<StockBrand | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      this.brandService
        .getById(id)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => this.editedBrand.set(this.brandDtoMapper.ToStockBrandEntity(res)),
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockBrand(event: { id: number; obj: StockBrandUpdateDto }) {
    this.brandService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.brandEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `Another brand is already named "${event.obj.name}" !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockBrand() {
    this.exitEdit();
  }

  private exitEdit() {
    this.brandEditPanel()?.handleFormReset();
    this.editedBrand.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
