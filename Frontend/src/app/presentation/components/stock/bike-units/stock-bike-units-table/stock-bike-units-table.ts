import { Component, input, output } from '@angular/core';
import { StockBikeUnitTableRow } from '@components/stock/bike-units/stock-bike-unit-table-row/stock-bike-unit-table-row';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';

@Component({
  imports: [StockBikeUnitTableRow],
  selector: 'app-stock-bike-units-table',
  styleUrl: './stock-bike-units-table.scss',
  templateUrl: './stock-bike-units-table.html',
})
export class StockBikeUnitsTable {
  public readonly bikeUnits = input.required<StockBikeUnit[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();
  // id => label maps built by the page from the reference data.
  public readonly bikeModelLabels = input.required<ReadonlyMap<number, string>>();
  public readonly bikeModelBrandNames = input.required<ReadonlyMap<number, string>>();
  public readonly locationNames = input.required<ReadonlyMap<number, string>>();

  public onEditStockBikeUnitEvent = output<number>();
  public onDeleteStockBikeUnitEvent = output<StockBikeUnit>();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers: string[] = ['#', 'Serial number', 'Bike model', 'Brand', 'Location', 'Status', 'Actions'];

  protected handleEditStockBikeUnit(id: number) {
    this.onEditStockBikeUnitEvent.emit(id);
  }
  protected handleDeleteStockBikeUnit(bikeUnit: StockBikeUnit) {
    this.onDeleteStockBikeUnitEvent.emit(bikeUnit);
  }
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
