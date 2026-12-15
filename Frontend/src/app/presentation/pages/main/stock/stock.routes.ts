import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_REFERENCE_DATA_ROLES } from '@infrastructure/services/stock/stock-permissions-service';

// Child routes of /main/stock, one per entry of the sub-menu (stock-page.html):
// articles, bike-models, bike-units, brands, categories, locations, vat-rates.
// Each resource has its own <resource>.routes.ts ('' = list, 'add', 'edit/:id').
// Brands, Categories, Locations and VAT rates : STOCK_REFERENCE_DATA_ROLES only (no Mechanic), the guard
// on the parent route also protects list / add / edit. Articles, Bike models, Bike units : every role.
export const routes: Routes = [
  {
    path: 'articles',
    loadChildren: () => import('@pages/main/stock/articles/stock-articles.routes').then((m) => m.routes),
  },
  {
    path: 'bike-models',
    loadChildren: () => import('@pages/main/stock/bike-models/stock-bike-models.routes').then((m) => m.routes),
  },
  {
    path: 'bike-units',
    loadChildren: () => import('@pages/main/stock/bike-units/stock-bike-units.routes').then((m) => m.routes),
  },
  {
    path: 'brands',
    canActivate: [RoleGuard],
    data: { roles: STOCK_REFERENCE_DATA_ROLES },
    loadChildren: () => import('@pages/main/stock/brands/stock-brands.routes').then((m) => m.routes),
  },
  {
    path: 'categories',
    canActivate: [RoleGuard],
    data: { roles: STOCK_REFERENCE_DATA_ROLES },
    loadChildren: () => import('@pages/main/stock/categories/stock-categories.routes').then((m) => m.routes),
  },
  {
    path: 'locations',
    canActivate: [RoleGuard],
    data: { roles: STOCK_REFERENCE_DATA_ROLES },
    loadChildren: () => import('@pages/main/stock/locations/stock-locations.routes').then((m) => m.routes),
  },
  {
    path: 'vat-rates',
    canActivate: [RoleGuard],
    data: { roles: STOCK_REFERENCE_DATA_ROLES },
    loadChildren: () => import('@pages/main/stock/vat-rates/stock-vat-rates.routes').then((m) => m.routes),
  },
  {
    path: '',
    redirectTo: 'articles',
    pathMatch: 'full',
  },
];
