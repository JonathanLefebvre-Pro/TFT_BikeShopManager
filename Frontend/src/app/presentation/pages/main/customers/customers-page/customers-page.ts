import { Component } from '@angular/core';
import { RouterLink, RouterOutlet, RouterLinkActive } from '@angular/router';
import { NavMenu } from '@components/shared/nav-menu/nav-menu';

@Component({
  imports: [NavMenu, RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-customers-page',
  styleUrl: './customers-page.scss',
  templateUrl: './customers-page.html',
})
export class CustomersPage {}
