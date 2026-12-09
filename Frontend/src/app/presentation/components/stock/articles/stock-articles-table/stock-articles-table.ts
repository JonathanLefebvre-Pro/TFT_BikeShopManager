import { Component, input, output } from '@angular/core';
import { StockArticleTableRow } from '@components/stock/articles/stock-article-table-row/stock-article-table-row';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';

@Component({
  imports: [StockArticleTableRow],
  selector: 'app-stock-articles-table',
  styleUrl: './stock-articles-table.scss',
  templateUrl: './stock-articles-table.html',
})
export class StockArticlesTable {
  public readonly articles = input.required<StockArticle[]>();
  public readonly currentPageNumber = input.required<number>();
  public readonly maxPagesNumber = input.required<number>();
  // id => label maps built by the page from the referentials.
  public readonly brandNames = input.required<ReadonlyMap<number, string>>();
  public readonly categoryPaths = input.required<ReadonlyMap<number, string>>();
  public readonly vatRates = input.required<ReadonlyMap<number, StockVatRate>>();

  public onEditStockArticleEvent = output<number>();
  public onDeleteStockArticleEvent = output<StockArticle>();
  public onEnableStockArticleEvent = output<number>();
  public onDisableStockArticleEvent = output<number>();
  public onNextPageEvent = output();
  public onPreviousPageEvent = output();

  protected readonly emptyMessage = 'There is nothing to display !';
  protected readonly headers: string[] = ['#', 'Name', 'Brand', 'Category', 'Price', 'Stock', 'Active', 'Actions'];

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
  protected handleToNextPage() {
    this.onNextPageEvent.emit();
  }
  protected handleToPreviousPage() {
    this.onPreviousPageEvent.emit();
  }
}
