import { Routes } from '@angular/router';
import { StockArticlesListPage } from './stock-articles-list-page/stock-articles-list-page';
import { StockArticlesAddPage } from './stock-articles-add-page/stock-articles-add-page';
import { StockArticlesEditPage } from './stock-articles-edit-page/stock-articles-edit-page';

// /main/stock/articles : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockArticlesListPage, title: 'Articles' },
  { path: 'add', component: StockArticlesAddPage, title: 'Add article' },
  { path: 'edit/:id', component: StockArticlesEditPage, title: 'Edit article' },
];
