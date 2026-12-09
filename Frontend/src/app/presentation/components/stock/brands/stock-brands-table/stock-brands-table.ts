import { Component, input, output } from '@angular/core';
import { StockBrandTableRow } from '@components/stock/brands/stock-brand-table-row/stock-brand-table-row';
import { StockBrand } from '@domain/Stock/stock-brand';

@Component({
  imports: [StockBrandTableRow],
  selector: 'app-stock-brands-table',
  styleUrl: './stock-brands-table.scss',
  templateUrl: './stock-brands-table.html',
})
export class StockBrandsTable {
  public readonly brands = input.required<StockBrand[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();

  public onEditStockBrandEvent = output<number>();
  public onDeleteStockBrandEvent = output<StockBrand>();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers: string[] = ['#', 'Name', 'Actions'];

  protected handleEditStockBrand(id: number) {
    this.onEditStockBrandEvent.emit(id);
  }
  protected handleDeleteStockBrand(brand: StockBrand) {
    this.onDeleteStockBrandEvent.emit(brand);
  }
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
