import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockBikeUnitsListPage } from './stock-bike-units-list-page/stock-bike-units-list-page';
import { StockBikeUnitsAddPage } from './stock-bike-units-add-page/stock-bike-units-add-page';
import { StockBikeUnitsEditPage } from './stock-bike-units-edit-page/stock-bike-units-edit-page';

// /main/stock/bike-units : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockBikeUnitsListPage, title: 'Bike units' },
  {
    path: 'add',
    component: StockBikeUnitsAddPage,
    title: 'Add bike unit',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockBikeUnitsEditPage,
    title: 'Edit bike unit',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
