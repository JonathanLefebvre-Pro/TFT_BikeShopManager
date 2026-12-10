import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, input, output, signal } from '@angular/core';
import { EmptyStringPlaceholderPipe } from '@appCore/pipes/empty-string-placeholder-pipe';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit, matToggleOff, matToggleOn } from '@ng-icons/material-icons/baseline';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';
import { StockImage } from '@domain/Stock/stock-image';
import { StockImageGallery } from '@components/stock/images/stock-image-gallery/stock-image-gallery';
import { StockImageOwner } from '@components/stock/images/stock-image-form-panel/stock-image-form-panel';

@Component({
  imports: [NgIcon, CurrencyPipe, EmptyStringPlaceholderPipe, StockImageGallery],
  selector: 'app-stock-article-table-row',
  styleUrl: './stock-article-table-row.scss',
  templateUrl: './stock-article-table-row.html',
  providers: [provideIcons({ matEdit, matDelete, matToggleOn, matToggleOff })],
  host: { '[class.show-purchase-prices]': 'showPurchasePrices()' },
})
export class StockArticleTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly article = input.required<StockArticle>();
  // Labels resolved by the page from the reference data (the API only returns the ids).
  public readonly brandName = input<string | null>(null);
  public readonly categoryPath = input<string | null>(null);
  public readonly vatRate = input<StockVatRate | null>(null);
  // Purchase price and VAT rate columns (hidden when the screen is shown to a customer).
  public readonly showPurchasePrices = input<boolean>(true);
  // Images of this article, shown (and managed) in the details.
  public readonly images = input<StockImage[]>([]);
  protected readonly imageOwner = computed<StockImageOwner>(() => ({ articleId: this.article().id, bikeModelId: null }));

  public onEditStockArticleEvent = output<number>();
  public onDeleteStockArticleEvent = output<StockArticle>();
  public onEnableStockArticleEvent = output<number>();
  public onDisableStockArticleEvent = output<number>();
  public onStockImagesChangedEvent = output();

  protected readonly displayDetails = signal<boolean>(false);

  // An article with images cannot be deleted (API : 409 StockArticleError.InUse "Article is used by 1 Images !").
  protected readonly deleteBlockedReason = computed<string | null>(() => {
    const images = this.images().length;
    return images > 0 ? `Delete its ${images} image${images > 1 ? 's' : ''} first` : null;
  });

  // Stock at or below the minimum quantity : to reorder.
  protected readonly isLowStock = computed(
    () => this.article().availableQuantity <= this.article().minQuantity,
  );

  protected handleStockImagesChanged() {
    this.onStockImagesChangedEvent.emit();
  }

  protected handleToggleDetails() {
    this.displayDetails.update((display) => !display);
  }

  protected handleEditStockArticle(event: Event) {
    event.stopPropagation();
    this.onEditStockArticleEvent.emit(this.article().id);
  }

  protected handleDeleteStockArticle(event: Event) {
    event.stopPropagation();
    if (this.deleteBlockedReason() !== null) return;
    this.onDeleteStockArticleEvent.emit(this.article());
  }

  protected handleEnableStockArticle(event: Event) {
    event.stopPropagation();
    this.onEnableStockArticleEvent.emit(this.article().id);
  }

  protected handleDisableStockArticle(event: Event) {
    event.stopPropagation();
    this.onDisableStockArticleEvent.emit(this.article().id);
  }
}
