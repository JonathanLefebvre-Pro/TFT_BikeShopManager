import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockCategoryUpdateDto } from '@appCore/dtos/stock/categories/stockCategoryUpdateDto';
import { StockCategoryEditPanel } from '@components/stock/categories/stock-category-edit-panel/stock-category-edit-panel';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockCategoryService } from '@infrastructure/services/stock/stock-category-service';
import { StockCategoryDtoMapper } from '@mappers/stock/categories/stock-category-dto-mapper';

@Component({
  imports: [StockCategoryEditPanel],
  selector: 'app-stock-categories-edit-page',
  styleUrl: './stock-categories-edit-page.scss',
  templateUrl: './stock-categories-edit-page.html',
})
export class StockCategoriesEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly categoryService = inject(StockCategoryService);
  private readonly categoryDtoMapper = inject(StockCategoryDtoMapper);

  protected readonly categoryEditPanel = viewChild(StockCategoryEditPanel);
  protected readonly editedCategory = signal<StockCategory | null>(null);
  protected readonly loadingError = signal<boolean>(false);
  // All the categories, for the parent list of the form.
  protected readonly categories = signal<StockCategory[]>([]);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      forkJoin({ category: this.categoryService.getById(id), categories: this.categoryService.get() })
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => {
            this.categories.set(this.categoryDtoMapper.ToStockCategoryEntities(res.categories));
            this.editedCategory.set(this.categoryDtoMapper.ToStockCategoryEntity(res.category));
          },
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockCategory(event: { id: number; obj: StockCategoryUpdateDto }) {
    this.categoryService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.categoryEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `Another category of the ${event.obj.domain} domain is already named "${event.obj.name}" !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockCategory() {
    this.exitEdit();
  }

  private exitEdit() {
    this.categoryEditPanel()?.handleFormReset();
    this.editedCategory.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
