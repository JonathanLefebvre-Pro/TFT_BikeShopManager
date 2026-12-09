import { Component, input, output } from '@angular/core';
import { StockVatRateTableRow } from '@components/stock/vat-rates/stock-vat-rate-table-row/stock-vat-rate-table-row';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';

@Component({
  imports: [StockVatRateTableRow],
  selector: 'app-stock-vat-rates-table',
  styleUrl: './stock-vat-rates-table.scss',
  templateUrl: './stock-vat-rates-table.html',
})
export class StockVatRatesTable {
  public readonly vatRates = input.required<StockVatRate[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();

  public onEditStockVatRateEvent = output<number>();
  public onDeleteStockVatRateEvent = output<StockVatRate>();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers: string[] = ['#', 'Label', 'Rate', 'Actions'];

  protected handleEditStockVatRate(id: number) {
    this.onEditStockVatRateEvent.emit(id);
  }
  protected handleDeleteStockVatRate(vatRate: StockVatRate) {
    this.onDeleteStockVatRateEvent.emit(vatRate);
  }
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
