import { Routes } from '@angular/router';
import { StockLocationsListPage } from './stock-locations-list-page/stock-locations-list-page';
import { StockLocationsAddPage } from './stock-locations-add-page/stock-locations-add-page';
import { StockLocationsEditPage } from './stock-locations-edit-page/stock-locations-edit-page';

// /main/stock/locations : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockLocationsListPage, title: 'Locations' },
  { path: 'add', component: StockLocationsAddPage, title: 'Add location' },
  { path: 'edit/:id', component: StockLocationsEditPage, title: 'Edit location' },
];
