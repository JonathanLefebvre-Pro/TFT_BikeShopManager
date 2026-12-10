import { CurrencyPipe } from '@angular/common';
import { Component, inject, input, output, signal } from '@angular/core';
import { EmptyStringPlaceholderPipe } from '@appCore/pipes/empty-string-placeholder-pipe';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit, matToggleOff, matToggleOn } from '@ng-icons/material-icons/baseline';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NgIcon, CurrencyPipe, EmptyStringPlaceholderPipe],
  selector: 'app-stock-bike-model-table-row',
  styleUrl: './stock-bike-model-table-row.scss',
  templateUrl: './stock-bike-model-table-row.html',
  providers: [provideIcons({ matEdit, matDelete, matToggleOn, matToggleOff })],
  host: { '[class.show-purchase-prices]': 'showPurchasePrices()' },
})
export class StockBikeModelTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly bikeModel = input.required<StockBikeModel>();
  // Labels resolved by the page from the reference data (the API only returns the ids).
  public readonly brandName = input<string | null>(null);
  public readonly categoryPath = input<string | null>(null);
  public readonly vatRate = input<StockVatRate | null>(null);
  // Purchase price and VAT rate columns (hidden when the screen is shown to a customer).
  public readonly showPurchasePrices = input<boolean>(true);
  // Number of bike units of this model : a model with units cannot be deleted (API : 409 InUse).
  public readonly unitsCount = input<number>(0);

  public onEditStockBikeModelEvent = output<number>();
  public onDeleteStockBikeModelEvent = output<StockBikeModel>();
  public onEnableStockBikeModelEvent = output<number>();
  public onDisableStockBikeModelEvent = output<number>();

  protected readonly displayDetails = signal<boolean>(false);

  protected handleToggleDetails() {
    this.displayDetails.update((display) => !display);
  }

  protected handleEditStockBikeModel(event: Event) {
    event.stopPropagation();
    this.onEditStockBikeModelEvent.emit(this.bikeModel().id);
  }

  protected handleDeleteStockBikeModel(event: Event) {
    event.stopPropagation();
    if (this.unitsCount() > 0) return;
    this.onDeleteStockBikeModelEvent.emit(this.bikeModel());
  }

  protected handleEnableStockBikeModel(event: Event) {
    event.stopPropagation();
    this.onEnableStockBikeModelEvent.emit(this.bikeModel().id);
  }

  protected handleDisableStockBikeModel(event: Event) {
    event.stopPropagation();
    this.onDisableStockBikeModelEvent.emit(this.bikeModel().id);
  }
}
