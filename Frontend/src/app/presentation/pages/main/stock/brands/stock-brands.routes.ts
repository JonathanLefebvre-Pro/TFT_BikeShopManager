import { Routes } from '@angular/router';
import { StockBrandsListPage } from './stock-brands-list-page/stock-brands-list-page';
import { StockBrandsAddPage } from './stock-brands-add-page/stock-brands-add-page';
import { StockBrandsEditPage } from './stock-brands-edit-page/stock-brands-edit-page';

// /main/stock/brands : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockBrandsListPage, title: 'Brands' },
  { path: 'add', component: StockBrandsAddPage, title: 'Add brand' },
  { path: 'edit/:id', component: StockBrandsEditPage, title: 'Edit brand' },
];
