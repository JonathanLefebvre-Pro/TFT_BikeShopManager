import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet, RouterLinkActive } from '@angular/router';
import { NavMenu } from '@components/shared/nav-menu/nav-menu';
import { EmployeePermissions } from '@infrastructure/services/employees/employee-permissions-service';

@Component({
  imports: [NavMenu, RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-employees-page',
  styleUrl: './employees-page.scss',
  templateUrl: './employees-page.html',
})
export class EmployeesPage {
  // The "List" tab is hidden when the role cannot read the employees.
  protected readonly permissions = inject(EmployeePermissions);
}
