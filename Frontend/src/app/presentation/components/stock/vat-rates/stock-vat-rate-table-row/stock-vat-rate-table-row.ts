import { Component, inject, input, output } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NgIcon, DecimalPipe],
  selector: 'app-stock-vat-rate-table-row',
  styleUrl: './stock-vat-rate-table-row.scss',
  templateUrl: './stock-vat-rate-table-row.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockVatRateTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly vatRate = input.required<StockVatRate>();

  public onEditStockVatRateEvent = output<number>();
  public onDeleteStockVatRateEvent = output<StockVatRate>();

  protected handleEditStockVatRate(event: Event) {
    event.stopPropagation();
    this.onEditStockVatRateEvent.emit(this.vatRate().id);
  }

  protected handleDeleteStockVatRate(event: Event) {
    event.stopPropagation();
    this.onDeleteStockVatRateEvent.emit(this.vatRate());
  }
}
