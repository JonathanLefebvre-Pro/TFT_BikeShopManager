import { Component, input, output } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';
import { StockLocation } from '@domain/Stock/stock-location';

@Component({
  imports: [NgIcon],
  selector: 'app-stock-location-table-row',
  styleUrl: './stock-location-table-row.scss',
  templateUrl: './stock-location-table-row.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockLocationTableRow {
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
