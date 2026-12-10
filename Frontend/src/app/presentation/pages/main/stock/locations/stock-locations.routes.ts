import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockLocationsListPage } from './stock-locations-list-page/stock-locations-list-page';
import { StockLocationsAddPage } from './stock-locations-add-page/stock-locations-add-page';
import { StockLocationsEditPage } from './stock-locations-edit-page/stock-locations-edit-page';

// /main/stock/locations : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockLocationsListPage, title: 'Locations' },
  {
    path: 'add',
    component: StockLocationsAddPage,
    title: 'Add location',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockLocationsEditPage,
    title: 'Edit location',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
