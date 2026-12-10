import { Component, computed, input, output } from '@angular/core';
import { StockImage } from '@domain/Stock/stock-image';
import { StockArticleTableRow } from '@components/stock/articles/stock-article-table-row/stock-article-table-row';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';

@Component({
  imports: [StockArticleTableRow],
  selector: 'app-stock-articles-table',
  styleUrl: './stock-articles-table.scss',
  templateUrl: './stock-articles-table.html',
  host: { '[class.show-purchase-prices]': 'showPurchasePrices()' },
})
export class StockArticlesTable {
  public readonly articles = input.required<StockArticle[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();
  // id => label maps built by the page from the reference data.
  public readonly brandNames = input.required<ReadonlyMap<number, string>>();
  public readonly categoryPaths = input.required<ReadonlyMap<number, string>>();
  public readonly vatRates = input.required<ReadonlyMap<number, StockVatRate>>();
  // Purchase price and VAT rate columns (hidden when the screen is shown to a customer).
  public readonly showPurchasePrices = input<boolean>(true);
  // article id => its images (products without images are absent).
  public readonly images = input<ReadonlyMap<number, StockImage[]>>(new Map());

  public onEditStockArticleEvent = output<number>();
  public onDeleteStockArticleEvent = output<StockArticle>();
  public onEnableStockArticleEvent = output<number>();
  public onDisableStockArticleEvent = output<number>();
  public onStockImagesChangedEvent = output();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers = computed<string[]>(() => [
    '#',
    'Name',
    'Brand',
    'Category',
    ...(this.showPurchasePrices() ? ['Purchase price', 'VAT'] : []),
    'Sale price',
    'Stock',
    'Active',
    'Actions',
  ]);

  protected handleEditStockArticle(id: number) {
    this.onEditStockArticleEvent.emit(id);
  }
  protected handleDeleteStockArticle(article: StockArticle) {
    this.onDeleteStockArticleEvent.emit(article);
  }
  protected handleEnableStockArticle(id: number) {
    this.onEnableStockArticleEvent.emit(id);
  }
  protected handleDisableStockArticle(id: number) {
    this.onDisableStockArticleEvent.emit(id);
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
