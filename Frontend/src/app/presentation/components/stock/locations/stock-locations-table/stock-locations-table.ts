import { Component, input, output } from '@angular/core';
import { StockLocationTableRow } from '@components/stock/locations/stock-location-table-row/stock-location-table-row';
import { StockLocation } from '@domain/Stock/stock-location';

@Component({
  imports: [StockLocationTableRow],
  selector: 'app-stock-locations-table',
  styleUrl: './stock-locations-table.scss',
  templateUrl: './stock-locations-table.html',
})
export class StockLocationsTable {
  public readonly locations = input.required<StockLocation[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();

  public onEditStockLocationEvent = output<number>();
  public onDeleteStockLocationEvent = output<StockLocation>();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers: string[] = ['#', 'Name', 'Actions'];

  protected handleEditStockLocation(id: number) {
    this.onEditStockLocationEvent.emit(id);
  }
  protected handleDeleteStockLocation(location: StockLocation) {
    this.onDeleteStockLocationEvent.emit(location);
  }
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
