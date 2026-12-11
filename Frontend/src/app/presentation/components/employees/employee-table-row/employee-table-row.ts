import { Employee } from '@/app/domain/Employees/employee';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, input, OnChanges, output, signal, SimpleChanges } from '@angular/core';
import { EmptyStringPlaceholderPipe } from '@/app/appCore/pipes/empty-string-placeholder-pipe';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { EmployeePermissions } from '@infrastructure/services/employees/employee-permissions-service';
import { matAccountCircle, matEdit, matNoAccounts } from '@ng-icons/material-icons/baseline';

@Component({
  imports: [DatePipe, EmptyStringPlaceholderPipe, NgIcon],
  selector: 'app-employee-table-row',
  styleUrl: './employee-table-row.scss',
  templateUrl: './employee-table-row.html',
  providers: [provideIcons({matNoAccounts, matAccountCircle, matEdit})]
})
export class EmployeeTableRow implements OnChanges {
  
  public employee = input.required<Employee>();
  // True on the row of the connected employee : they cannot disable their own account.
  public readonly disableActivationButton = input<boolean>(false);
  // Action buttons disabled (with the reason as tooltip) when the role of the connected user does not allow them.
  protected readonly permissions = inject(EmployeePermissions);
  // Tooltip of a disabled Enable / Disable button : the role first, then the own account.
  protected readonly activationDeniedReason = computed<string | null>(
    () =>
      this.permissions.writeDeniedReason() ??
      (this.disableActivationButton() ? 'You cannot disable your own account' : null),
  );
  protected isEditModeEnabled = signal<boolean>(false);
  protected displayDetails = signal<boolean>(false);

  public onEnableEmployeeEvent = output<number>();
  public onDisableEmployeeEvent = output<number>();
  public onEditEmployeeEvent = output<number>();
  public onDisplayDetailsEmployeeEvent = output<number>();

  public ngOnChanges(changes: SimpleChanges): void {
    this.isEditModeEnabled.set(false);
  }

  protected handleEnableEmployee(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    this.onEnableEmployeeEvent.emit(this.employee().id);
  }

  protected handleDisableEmployee(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    this.onDisableEmployeeEvent.emit(this.employee().id);
  }

  protected handleEditEmployee(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    this.isEditModeEnabled.set(true);
    this.onEditEmployeeEvent.emit(this.employee().id);
  }

  protected handleDisplayDetails() {
    this.onDisplayDetailsEmployeeEvent.emit(this.employee().id);
    this.displayDetails.set(!this.displayDetails());
  }

  public disableEditMode() {
    this.isEditModeEnabled.set(true);
  }
  public enableEditMode() {
    this.isEditModeEnabled.set(false);
  }
    public hideDetailsPanel() {
    this.displayDetails.set(false);
  }
}