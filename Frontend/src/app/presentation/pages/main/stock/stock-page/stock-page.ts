import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NavMenu } from '@components/shared/nav-menu/nav-menu';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [NavMenu, RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-stock-page',
  styleUrl: './stock-page.scss',
  templateUrl: './stock-page.html',
})
export class StockPage {
  protected readonly permissions = inject(StockPermissions);
}
