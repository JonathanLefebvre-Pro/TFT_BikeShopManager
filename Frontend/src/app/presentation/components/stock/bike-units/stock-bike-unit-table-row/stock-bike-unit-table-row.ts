import { Component, computed, inject, input, output, signal } from '@angular/core';
import { EmptyStringPlaceholderPipe } from '@appCore/pipes/empty-string-placeholder-pipe';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';
import { getStockBikeUnitStatusLabel } from '@infrastructure/utilities/stock-bike-unit-utility';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NgIcon, EmptyStringPlaceholderPipe],
  selector: 'app-stock-bike-unit-table-row',
  styleUrl: './stock-bike-unit-table-row.scss',
  templateUrl: './stock-bike-unit-table-row.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockBikeUnitTableRow {
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(StockPermissions);
  public readonly bikeUnit = input.required<StockBikeUnit>();
  // Labels resolved by the page from the reference data (the API only returns the ids).
  public readonly bikeModelLabel = input<string | null>(null);
  public readonly brandName = input<string | null>(null);
  public readonly locationName = input<string | null>(null);

  public onEditStockBikeUnitEvent = output<number>();
  public onDeleteStockBikeUnitEvent = output<StockBikeUnit>();

  // Details : the columns hidden on small screens.
  protected readonly displayDetails = signal<boolean>(false);

  protected readonly statusLabel = computed(() => getStockBikeUnitStatusLabel(this.bikeUnit().status));
  // A sold bike unit can neither be edited nor deleted anymore.
  protected readonly isSold = computed(() => this.bikeUnit().status === 'Sold');
  // Delete is refused for a sold unit, and for a reserved one (promised to a customer) :
  // the reservation must first be cancelled by setting the status back to "In stock".
  protected readonly deleteDisabledReason = computed<string | null>(() => {
    switch (this.bikeUnit().status) {
      case 'Sold':
        return 'A sold bike unit cannot be deleted';
      case 'Reserved':
        return 'Set the status back to In stock before deleting';
      default:
        return null;
    }
  });

  protected handleToggleDetails() {
    this.displayDetails.update((display) => !display);
  }

  protected handleEditStockBikeUnit(event: Event) {
    event.stopPropagation();
    if (this.isSold()) return;
    this.onEditStockBikeUnitEvent.emit(this.bikeUnit().id);
  }

  protected handleDeleteStockBikeUnit(event: Event) {
    event.stopPropagation();
    if (this.deleteDisabledReason() !== null) return;
    this.onDeleteStockBikeUnitEvent.emit(this.bikeUnit());
  }
}
