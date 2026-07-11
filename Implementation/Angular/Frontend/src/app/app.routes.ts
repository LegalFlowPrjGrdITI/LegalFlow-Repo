import { Routes } from '@angular/router';
import { authRoutes } from './features/auth/auth.routes';
import { dashboardRoutes } from './features/dashboard/dashboard.routes';
import { documentsRoutes } from './features/documents/documents.routes';
import { DashboardLayout } from './shared/components/dashboard-layout/dashboard-layout';

export const routes: Routes = [

  {
    path: 'auth',
    children: authRoutes
  },

  {
    path: '',
    component: DashboardLayout,
    children: [
      {
        path: 'dashboard',
        children: dashboardRoutes
      },
      {
        path: 'documents',
        children: documentsRoutes
      }
    ]
  },

  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  }

];