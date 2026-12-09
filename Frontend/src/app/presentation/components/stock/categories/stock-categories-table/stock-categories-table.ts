import { Component, input, output } from '@angular/core';
import { StockCategoryTableRow } from '@components/stock/categories/stock-category-table-row/stock-category-table-row';
import { StockCategory } from '@domain/Stock/stock-category';

@Component({
  imports: [StockCategoryTableRow],
  selector: 'app-stock-categories-table',
  styleUrl: './stock-categories-table.scss',
  templateUrl: './stock-categories-table.html',
})
export class StockCategoriesTable {
  public readonly categories = input.required<StockCategory[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();
  // id => full path ("Components > Brakes"), used to display the parent of each category.
  public readonly categoryPaths = input.required<ReadonlyMap<number, string>>();
  // parent id => number of direct sub-categories (computed on all the categories, not only the displayed page).
  public readonly childrenCounts = input.required<ReadonlyMap<number, number>>();

  public onEditStockCategoryEvent = output<number>();
  public onDeleteStockCategoryEvent = output<StockCategory>();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers: string[] = ['#', 'Name', 'Domain', 'Parent', 'Description', 'Actions'];

  protected handleEditStockCategory(id: number) {
    this.onEditStockCategoryEvent.emit(id);
  }
  protected handleDeleteStockCategory(category: StockCategory) {
    this.onDeleteStockCategoryEvent.emit(category);
  }
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
