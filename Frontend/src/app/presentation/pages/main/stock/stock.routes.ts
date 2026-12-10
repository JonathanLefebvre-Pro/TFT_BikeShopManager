import { Routes } from '@angular/router';

// Child routes of /main/stock, one per entry of the sub-menu (stock-page.html):
// articles, bike-models, bike-units, brands, categories, locations, vat-rates.
// Each resource has its own <resource>.routes.ts ('' = list, 'add', 'edit/:id').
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
    path: 'brands',
    loadChildren: () => import('@pages/main/stock/brands/stock-brands.routes').then((m) => m.routes),
  },
  {
    path: 'categories',
    loadChildren: () => import('@pages/main/stock/categories/stock-categories.routes').then((m) => m.routes),
  },
  {
    path: 'locations',
    loadChildren: () => import('@pages/main/stock/locations/stock-locations.routes').then((m) => m.routes),
  },
  {
    path: 'vat-rates',
    loadChildren: () => import('@pages/main/stock/vat-rates/stock-vat-rates.routes').then((m) => m.routes),
  },
  {
    path: '',
    redirectTo: 'articles',
    pathMatch: 'full',
  },
];
