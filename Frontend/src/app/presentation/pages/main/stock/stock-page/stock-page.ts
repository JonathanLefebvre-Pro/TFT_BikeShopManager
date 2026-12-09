import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-stock-page',
  styleUrl: './stock-page.scss',
  templateUrl: './stock-page.html',
})
export class StockPage {}
