import { Routes } from '@angular/router';
import { StockBikeUnitsListPage } from './stock-bike-units-list-page/stock-bike-units-list-page';
import { StockBikeUnitsAddPage } from './stock-bike-units-add-page/stock-bike-units-add-page';
import { StockBikeUnitsEditPage } from './stock-bike-units-edit-page/stock-bike-units-edit-page';

// /main/stock/bike-units : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockBikeUnitsListPage, title: 'Bike units' },
  { path: 'add', component: StockBikeUnitsAddPage, title: 'Add bike unit' },
  { path: 'edit/:id', component: StockBikeUnitsEditPage, title: 'Edit bike unit' },
];
