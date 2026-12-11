import { Component } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matStorefront } from '@ng-icons/material-icons/baseline';

@Component({
  imports: [NgIcon],
  providers: [provideIcons({ matStorefront })],
  selector: 'app-shop-page',
  styleUrl: './shop-page.scss',
  templateUrl: './shop-page.html',
})
export class ShopPage {}
