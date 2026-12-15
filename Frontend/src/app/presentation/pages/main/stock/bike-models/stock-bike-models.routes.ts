import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockBikeModelsListPage } from './stock-bike-models-list-page/stock-bike-models-list-page';
import { StockBikeModelsAddPage } from './stock-bike-models-add-page/stock-bike-models-add-page';
import { StockBikeModelsEditPage } from './stock-bike-models-edit-page/stock-bike-models-edit-page';

// /main/stock/bikeModels : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockBikeModelsListPage, title: 'Bike models' },
  {
    path: 'add',
    component: StockBikeModelsAddPage,
    title: 'Add bike model',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockBikeModelsEditPage,
    title: 'Edit bike model',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
