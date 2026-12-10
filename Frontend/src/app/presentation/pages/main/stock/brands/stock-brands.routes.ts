import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockBrandsListPage } from './stock-brands-list-page/stock-brands-list-page';
import { StockBrandsAddPage } from './stock-brands-add-page/stock-brands-add-page';
import { StockBrandsEditPage } from './stock-brands-edit-page/stock-brands-edit-page';

// /main/stock/brands : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockBrandsListPage, title: 'Brands' },
  {
    path: 'add',
    component: StockBrandsAddPage,
    title: 'Add brand',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockBrandsEditPage,
    title: 'Edit brand',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
