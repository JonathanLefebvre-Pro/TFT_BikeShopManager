import { Routes } from '@angular/router';
import { LoginPage } from '@pages/auth/login-page/login-page';
import { MainPage } from '@pages/main/main-page/main-page';
import { AuthGuard } from './infrastructure/guards/AuthGuard';
import { LoginGuard } from './infrastructure/guards/LoginGuard';
import { ErrorHandlerPage } from '@pages/error/error-handler-page/error-handler-page';

export const routes: Routes = [

    {
        path: '',
        component: LoginPage,
        title: 'Login',
        pathMatch: 'full',
        canActivate: [LoginGuard]
    },
    {
        path: 'main',
        component: MainPage,
        title: 'Main',
        loadChildren: () => import('@pages/main/main.routes').then(m => m.routes),
        canActivate: [AuthGuard]
    },
    {
        path: 'error',
        component: ErrorHandlerPage,
        title: 'Error'
    },
    {
        // Unknown routes show the same page as a refused access : nothing tells them apart.
        path: '**',
        redirectTo: 'error'
    }
];
