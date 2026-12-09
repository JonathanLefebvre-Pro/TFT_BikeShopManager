import { Routes } from '@angular/router';
import { StockCategoriesListPage } from './stock-categories-list-page/stock-categories-list-page';
import { StockCategoriesAddPage } from './stock-categories-add-page/stock-categories-add-page';
import { StockCategoriesEditPage } from './stock-categories-edit-page/stock-categories-edit-page';

// /main/stock/categories : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockCategoriesListPage, title: 'Categories' },
  { path: 'add', component: StockCategoriesAddPage, title: 'Add category' },
  { path: 'edit/:id', component: StockCategoriesEditPage, title: 'Edit category' },
];
