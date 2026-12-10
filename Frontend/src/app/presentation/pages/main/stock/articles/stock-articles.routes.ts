import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { StockArticlesListPage } from './stock-articles-list-page/stock-articles-list-page';
import { StockArticlesAddPage } from './stock-articles-add-page/stock-articles-add-page';
import { StockArticlesEditPage } from './stock-articles-edit-page/stock-articles-edit-page';

// /main/stock/articles : list (with an "Add" button), add, edit/:id. Add / edit : STOCK_WRITE_ROLES (list : every role allowed on this page).
export const routes: Routes = [
  { path: '', component: StockArticlesListPage, title: 'Articles' },
  {
    path: 'add',
    component: StockArticlesAddPage,
    title: 'Add article',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
  {
    path: 'edit/:id',
    component: StockArticlesEditPage,
    title: 'Edit article',
    canActivate: [RoleGuard],
    data: { roles: STOCK_WRITE_ROLES },
  },
];
