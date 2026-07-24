import { Routes } from '@angular/router';
import { authRoutes } from './features/auth/auth.routes';
import { legalCopilotRoutes } from './features/legal-copilot/legal-copilot.routes';
import { DashboardLayout } from './shared/components/dashboard-layout/dashboard-layout';
import { dashboardRoutes } from './features/dashboard/dashboard.routes';
import { documentsRoutes } from './features/documents/documents.routes';
import { SettingsComponent } from './features/settings/components/settings';
// import { DashboardLayout } from './shared/components/dashboard-layout/dashboard-layout';
import { LawsuitPage } from './features/legal-copilot/components/lawsuit/lawsuit';
import { ObjectionPage } from './features/legal-copilot/components/objection/objection';

import { Login } from './features/auth/components/login/login';
import { DocumentLibrary } from './features/document-library/Component/document-library';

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
      },

      {
        path: 'settings',
        component: SettingsComponent
      },
      {
        path: 'document-library',
        component: DocumentLibrary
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

  // {
  //   path:"mytest",
  //   component:ObjectionPage
  // }
];
