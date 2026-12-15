import { Component, inject, input, output } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NgIcon],
  selector: 'app-stock-brand-table-row',
  styleUrl: './stock-brand-table-row.scss',
  templateUrl: './stock-brand-table-row.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockBrandTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly brand = input.required<StockBrand>();

  public onEditStockBrandEvent = output<number>();
  public onDeleteStockBrandEvent = output<StockBrand>();

  protected handleEditStockBrand(event: Event) {
    event.stopPropagation();
    this.onEditStockBrandEvent.emit(this.brand().id);
  }

  protected handleDeleteStockBrand(event: Event) {
    event.stopPropagation();
    this.onDeleteStockBrandEvent.emit(this.brand());
  }
}
