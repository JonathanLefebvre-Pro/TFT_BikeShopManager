import { Routes } from '@angular/router';
import { StockBikeModelsListPage } from './stock-bike-models-list-page/stock-bike-models-list-page';
import { StockBikeModelsAddPage } from './stock-bike-models-add-page/stock-bike-models-add-page';
import { StockBikeModelsEditPage } from './stock-bike-models-edit-page/stock-bike-models-edit-page';

// /main/stock/bikeModels : list (with an "Add" button), add, edit/:id. No role restriction for now.
export const routes: Routes = [
  { path: '', component: StockBikeModelsListPage, title: 'Bike models' },
  { path: 'add', component: StockBikeModelsAddPage, title: 'Add bike model' },
  { path: 'edit/:id', component: StockBikeModelsEditPage, title: 'Edit bike model' },
];
