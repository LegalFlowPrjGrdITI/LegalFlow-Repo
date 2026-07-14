import { Routes } from '@angular/router';
import { authRoutes } from './features/auth/auth.routes';
import { legalCopilotRoutes } from './features/legal-copilot/legal-copilot.routes';
import { DashboardLayout } from './shared/components/dashboard-layout/dashboard-layout';
import { dashboardRoutes } from './features/dashboard/dashboard.routes';
import { documentsRoutes } from './features/documents/documents.routes';
import { Login } from './features/auth/components/login/login';


export const routes: Routes = [

  {
    path: 'auth',
    children: authRoutes
  },
{
  path:'login',
  component: Login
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
  },
  {
    path: 'legal-copilot',
    children: legalCopilotRoutes,
  },

  {
    path: 'client',
    loadChildren: () =>
      import('./features/client/client.routes')
        .then(m => m.CLIENT_ROUTES)
  }
];
