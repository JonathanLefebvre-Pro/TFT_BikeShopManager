import { Routes } from "@angular/router";
import { CustomersPage } from "./customers/customers-page/customers-page";
import { EmployeesPage } from "./employees/employees-page/employees-page";
import { StockPage } from "./stock/stock-page/stock-page";
import { ShopPage } from "./shop/shop-page/shop-page";

export const routes: Routes = [
    {
        path: 'customers',
        component: CustomersPage,
        title: 'Customers',
        loadChildren: () => import('@pages/main/customers/customers.routes').then(m => m.routes)
    },
    {
        path: 'employees',
        component: EmployeesPage,
        title: 'Employees',
        loadChildren: () => import('@pages/main/employees/employees.routes').then(m => m.routes)
    },
    {
        path: 'stock',
        component: StockPage,
        title: 'Stock',
        loadChildren: () => import('@pages/main/stock/stock.routes').then(m => m.routes)
    },
    {
        path: 'shop',
        component: ShopPage,
        title: 'Shop',
    },
    {
        path: '',
        redirectTo: 'customers',
        pathMatch: 'full'
    }/*,
    {
        path: '**',
        redirectTo: ''
    }*/
];