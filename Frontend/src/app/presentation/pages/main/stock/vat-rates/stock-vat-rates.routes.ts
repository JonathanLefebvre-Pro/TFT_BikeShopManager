import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockVatRatesListPage } from './stock-vat-rates-list-page/stock-vat-rates-list-page';
import { StockVatRatesAddPage } from './stock-vat-rates-add-page/stock-vat-rates-add-page';
import { StockVatRatesEditPage } from './stock-vat-rates-edit-page/stock-vat-rates-edit-page';

// /main/stock/vatRates : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockVatRatesListPage, title: 'VAT rates' },
  {
    path: 'add',
    component: StockVatRatesAddPage,
    title: 'Add VAT rate',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockVatRatesEditPage,
    title: 'Edit VAT rate',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
