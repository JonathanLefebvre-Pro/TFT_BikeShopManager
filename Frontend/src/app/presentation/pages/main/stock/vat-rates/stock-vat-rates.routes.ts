import { Routes } from '@angular/router';
import { StockVatRatesListPage } from './stock-vat-rates-list-page/stock-vat-rates-list-page';
import { StockVatRatesAddPage } from './stock-vat-rates-add-page/stock-vat-rates-add-page';
import { StockVatRatesEditPage } from './stock-vat-rates-edit-page/stock-vat-rates-edit-page';

// /main/stock/vatRates : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockVatRatesListPage, title: 'VAT rates' },
  { path: 'add', component: StockVatRatesAddPage, title: 'Add VAT rate' },
  { path: 'edit/:id', component: StockVatRatesEditPage, title: 'Edit VAT rate' },
];
