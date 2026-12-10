import { Component, inject, input, output } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';
import { StockLocation } from '@domain/Stock/stock-location';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NgIcon],
  selector: 'app-stock-location-table-row',
  styleUrl: './stock-location-table-row.scss',
  templateUrl: './stock-location-table-row.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockLocationTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly location = input.required<StockLocation>();

  public onEditStockLocationEvent = output<number>();
  public onDeleteStockLocationEvent = output<StockLocation>();

  protected handleEditStockLocation(event: Event) {
    event.stopPropagation();
    this.onEditStockLocationEvent.emit(this.location().id);
  }

  protected handleDeleteStockLocation(event: Event) {
    event.stopPropagation();
    this.onDeleteStockLocationEvent.emit(this.location());
  }
}
