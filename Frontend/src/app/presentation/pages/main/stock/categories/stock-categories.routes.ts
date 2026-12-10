import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockCategoriesListPage } from './stock-categories-list-page/stock-categories-list-page';
import { StockCategoriesAddPage } from './stock-categories-add-page/stock-categories-add-page';
import { StockCategoriesEditPage } from './stock-categories-edit-page/stock-categories-edit-page';

// /main/stock/categories : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockCategoriesListPage, title: 'Categories' },
  {
    path: 'add',
    component: StockCategoriesAddPage,
    title: 'Add category',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockCategoriesEditPage,
    title: 'Edit category',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
