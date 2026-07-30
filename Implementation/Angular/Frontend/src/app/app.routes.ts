import { Routes } from '@angular/router';
import { authRoutes } from './features/auth/auth.routes';
import { Login } from './features/auth/components/login/login';
import { dashboardRoutes } from './features/dashboard/dashboard.routes';
import { documentsRoutes } from './features/documents/documents.routes';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { lawyerChatAIRoutes } from './features/LawyerChatAI/lawyerchatai.routes';
import { legalCopilotRoutes } from './features/legal-copilot/legal-copilot.routes';
import { DashboardLayout } from './shared/components/dashboard-layout/dashboard-layout';
import { sessionsRoutes } from './features/sessions/sessions.routes';
import { SettingsComponent } from './features/settings/components/settings';
import { ocrRoutes } from './features/OCR/ocr-routes';
import { docLibRoutes } from './features/DocumentLibarary/doc-lib-routes';

export const routes: Routes = [
  {
    path: 'auth',
    children: authRoutes,
  },
  {
    path: 'login',
    component: Login,
  },
  {
    path: '',
    component: DashboardLayout,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Lawyer'],
    },
    children: [
      {
        path: 'dashboard',
        children: dashboardRoutes,
      },
      {
        path: 'documents',
        children: documentsRoutes,
      },
      {
        path: 'legal-copilot',
        children: legalCopilotRoutes,
      },
      {
        path: 'sessions',
        children: sessionsRoutes,
      },
      {
        path: 'lawyerChatAI',
        children: lawyerChatAIRoutes,
      },
      {
        path: 'lawyer-chat',
        loadComponent: () =>
          import(
            './features/LawyerChatClient/pages/lawyer-chat/lawyer-chat/lawyer-chat'
          ).then((c) => c.LawyerChat),
      },
      {
        path: 'settings',
        component: SettingsComponent,
      },
      {
        path: 'ocr',
        children: ocrRoutes,
      },

      {

      path: 'cases',
      loadChildren: () => import('../app/features/cases/cases.routes').then((m) => m.casesRoutes),
      },
      
     {
        path: 'docLib',
        children: docLibRoutes,
      },

    ],
  },
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
  {
    path: 'client',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Client'],
    },
    loadChildren: () =>
      import('./features/client/client.routes').then(
        (m) => m.CLIENT_ROUTES
      ),
  },
  

  {
    path: 'case',
    loadChildren: () =>
      import('./features/cases/cases.routes').then(
        (m) => m.casesRoutes
      ),
  },

  // {
  //   path: 'mytest',
  //   component: ObjectionPage,
  // }
];