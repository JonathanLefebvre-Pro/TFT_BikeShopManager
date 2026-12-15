import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockCategoryAddDto } from '@appCore/dtos/stock/categories/stockCategoryAddDto';
import { StockCategoryAddPanel } from '@components/stock/categories/stock-category-add-panel/stock-category-add-panel';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockCategoryDtoMapper } from '@mappers/stock/categories/stock-category-dto-mapper';
import { StockCategoryService } from '@infrastructure/services/stock/stock-category-service';

@Component({
  imports: [StockCategoryAddPanel],
  selector: 'app-stock-categories-add-page',
  styleUrl: './stock-categories-add-page.scss',
  templateUrl: './stock-categories-add-page.html',
})
export class StockCategoriesAddPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly categoryService = inject(StockCategoryService);
  private readonly categoryDtoMapper = inject(StockCategoryDtoMapper);

  protected readonly categoryAddPanel = viewChild(StockCategoryAddPanel);
  // All the categories, for the parent list of the form.
  protected readonly categories = signal<StockCategory[]>([]);

  public ngOnInit(): void {
    this.categoryService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.categories.set(this.categoryDtoMapper.ToStockCategoryEntities(res)),
        error: (error) => console.error(error),
      });
  }

  protected handleAddStockCategory(dto: StockCategoryAddDto) {
    this.categoryService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.categoryAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.categoryAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? `A category named "${dto.name}" already exists in the ${dto.domain} domain !`
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockCategory() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
