import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { LoginComponent } from './pages/login/login.component';
import { DashboardLayoutComponent } from './layouts/dashboard-layout/dashboard-layout.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'login',
  },
  {
    path: 'login',
    component: LoginComponent,
    canActivate: [guestGuard],
  },
  {
    path: 'dashboard',
    component: DashboardLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        component: DashboardComponent,
      },
      {
        path: 'invoices',
        component: DashboardComponent,
      },
      {
        path: 'products',
        component: DashboardComponent,
      },
      {
        path: 'reports',
        component: DashboardComponent,
      },
      {
        path: 'settings',
        component: DashboardComponent,
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'login',
  },
];
