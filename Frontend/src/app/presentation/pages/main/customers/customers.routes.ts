import { Routes } from "@angular/router";
import { RoleGuard } from "@infrastructure/guards/RoleGuards";
import { CUSTOMER_WRITE_ROLES } from "@infrastructure/services/customers/customer-permissions-service";
import { CustomersListPage } from "./customers-list-page/customers-list-page";
import { CustomersEditPage } from "./customers-edit-page/customers-edit-page";
import { CustomersAddPage } from "./customers-add-page/customers-add-page";

// List : every role. Add / edit : CUSTOMER_WRITE_ROLES.
export const routes: Routes = [
    {
        path: 'list',
        component: CustomersListPage,
    },
    {
        path: 'edit/:id',
        component: CustomersEditPage,
        canActivate: [RoleGuard],
        data: { roles: CUSTOMER_WRITE_ROLES }
    },
    {
        path: 'add',
        component: CustomersAddPage,
        canActivate: [RoleGuard],
        data: { roles: CUSTOMER_WRITE_ROLES }
    },
    {
        path: '',
        redirectTo: 'list',
        pathMatch: 'full'
    }
];
