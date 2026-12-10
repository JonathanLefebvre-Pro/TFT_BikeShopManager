import { Component, computed, input, output } from '@angular/core';
import { StockImage } from '@domain/Stock/stock-image';
import { StockBikeModelTableRow } from '@components/stock/bike-models/stock-bike-model-table-row/stock-bike-model-table-row';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';

@Component({
  imports: [StockBikeModelTableRow],
  selector: 'app-stock-bike-models-table',
  styleUrl: './stock-bike-models-table.scss',
  templateUrl: './stock-bike-models-table.html',
  host: { '[class.show-purchase-prices]': 'showPurchasePrices()' },
})
export class StockBikeModelsTable {
  public readonly bikeModels = input.required<StockBikeModel[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();
  // id => label maps built by the page from the reference data.
  public readonly brandNames = input.required<ReadonlyMap<number, string>>();
  public readonly categoryPaths = input.required<ReadonlyMap<number, string>>();
  public readonly vatRates = input.required<ReadonlyMap<number, StockVatRate>>();
  // bike model id => number of bike units (models without units are absent).
  public readonly unitsCounts = input.required<ReadonlyMap<number, number>>();
  // Purchase price and VAT rate columns (hidden when the screen is shown to a customer).
  public readonly showPurchasePrices = input<boolean>(true);
  // bike model id => its images (products without images are absent).
  public readonly images = input<ReadonlyMap<number, StockImage[]>>(new Map());

  public onEditStockBikeModelEvent = output<number>();
  public onDeleteStockBikeModelEvent = output<StockBikeModel>();
  public onEnableStockBikeModelEvent = output<number>();
  public onDisableStockBikeModelEvent = output<number>();
  public onStockImagesChangedEvent = output();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers = computed<string[]>(() => [
    '#',
    'Name',
    'Model',
    'Brand',
    'Category',
    ...(this.showPurchasePrices() ? ['Purchase price', 'VAT'] : []),
    'Sale price',
    'Units',
    'Active',
    'Actions',
  ]);

  protected handleEditStockBikeModel(id: number) {
    this.onEditStockBikeModelEvent.emit(id);
  }
  protected handleDeleteStockBikeModel(bikeModel: StockBikeModel) {
    this.onDeleteStockBikeModelEvent.emit(bikeModel);
  }
  protected handleEnableStockBikeModel(id: number) {
    this.onEnableStockBikeModelEvent.emit(id);
  }
  protected handleDisableStockBikeModel(id: number) {
    this.onDisableStockBikeModelEvent.emit(id);
  }
  protected handleStockImagesChanged() {
    this.onStockImagesChangedEvent.emit();
  }
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
