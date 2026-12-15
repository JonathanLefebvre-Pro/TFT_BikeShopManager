import { inject } from "@angular/core";
import { Routes } from "@angular/router";
import { EmployeesListPage } from "./employees-list-page/employees-list-page";
import { EmployeesEditPage } from "./employees-edit-page/employees-edit-page";
import { EmployeesAddPage } from "./employees-add-page/employees-add-page";
import { EmployeeProfilePage } from "./employee-profile-page/employee-profile-page";
import { RoleGuard } from "@/app/infrastructure/guards/RoleGuards";
import { EMPLOYEE_READ_ROLES, EMPLOYEE_WRITE_ROLES, EmployeePermissions } from "@infrastructure/services/employees/employee-permissions-service";

// List : EMPLOYEE_READ_ROLES. Add / edit : EMPLOYEE_WRITE_ROLES. Profile : every role.
export const routes: Routes = [
    {
        path: 'list',
        component: EmployeesListPage,
        canActivate: [RoleGuard],
        data: { roles: EMPLOYEE_READ_ROLES }
    },
    {
        path: 'edit/:id',
        component: EmployeesEditPage,
        canActivate: [RoleGuard],
        data: { roles: EMPLOYEE_WRITE_ROLES }
    },
    {
        path: 'add',
        component: EmployeesAddPage,
        canActivate: [RoleGuard],
        data: { roles: EMPLOYEE_WRITE_ROLES }
    },
    {
        path: 'profile',
        component: EmployeeProfilePage
    },
    {
        path: '',
        // The list for the roles that can read it, otherwise the profile (open to every role, e.g. Seller).
        redirectTo: () => inject(EmployeePermissions).canRead() ? 'list' : 'profile',
        pathMatch: 'full'
    }
];