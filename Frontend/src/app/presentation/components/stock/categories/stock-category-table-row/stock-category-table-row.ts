import { Component, inject, input, output, signal } from '@angular/core';
import { EmptyStringPlaceholderPipe } from '@appCore/pipes/empty-string-placeholder-pipe';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NgIcon, EmptyStringPlaceholderPipe],
  selector: 'app-stock-category-table-row',
  styleUrl: './stock-category-table-row.scss',
  templateUrl: './stock-category-table-row.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockCategoryTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly category = input.required<StockCategory>();
  // Full path of the parent ("Components > Brakes"), null for a root category.
  public readonly parentPath = input<string | null>(null);
  // Number of direct sub-categories : a parent category cannot be deleted (API : 409 InUse).
  public readonly childrenCount = input<number>(0);

  public onEditStockCategoryEvent = output<number>();
  public onDeleteStockCategoryEvent = output<StockCategory>();

  // Details : the columns hidden on small screens.
  protected readonly displayDetails = signal<boolean>(false);

  protected handleToggleDetails() {
    this.displayDetails.update((display) => !display);
  }

  protected handleEditStockCategory(event: Event) {
    event.stopPropagation();
    this.onEditStockCategoryEvent.emit(this.category().id);
  }

  protected handleDeleteStockCategory(event: Event) {
    event.stopPropagation();
    if (this.childrenCount() > 0) return;
    this.onDeleteStockCategoryEvent.emit(this.category());
  }
}
