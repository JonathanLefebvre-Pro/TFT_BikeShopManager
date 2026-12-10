import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';
import { STOCK_REFERENTIAL_ROLES } from '@pages/main/stock/stock-roles';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-stock-page',
  styleUrl: './stock-page.scss',
  templateUrl: './stock-page.html',
})
export class StockPage {
  protected readonly authService = inject(AuthService);
  protected readonly referentialRoles = STOCK_REFERENTIAL_ROLES;

  protected hasAnyRoles(roles: UserRoles[]) {
    return this.authService.hasAnyRoles<UserRoles>(roles);
  }
}
