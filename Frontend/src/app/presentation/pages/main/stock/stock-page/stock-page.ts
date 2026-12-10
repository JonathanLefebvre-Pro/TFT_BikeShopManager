import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-stock-page',
  styleUrl: './stock-page.scss',
  templateUrl: './stock-page.html',
})
export class StockPage {
  protected readonly permissions = inject(StockPermissions);
}
