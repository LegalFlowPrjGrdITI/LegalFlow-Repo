import { Routes } from '@angular/router';
import { ClientLayout } from './layouts/client-layout/client-layout';

import { Dashboard } from './pages/dashboard/dashboard';
import { LawyerProfile } from './pages/lawyer-profile/lawyer-profile';
import { ClientAiConsultation } from './pages/client-ai-consultation/client-ai-consultation';
import { CaseTracking } from './pages/case-tracking/case-tracking';
import { UploadDocument } from './pages/upload-document/upload-document';
import { LawyerChatComponent } from './pages/lawyer-chat/lawyer-chat';

export const CLIENT_ROUTES: Routes = [
  {
    path: '',
    component: ClientLayout,
    children: [
      {
        path: 'consultations',
        loadComponent: () =>
          import('./pages/consultation-list/consultation-list').then(
            (c) => c.ConsultationListComponent
          ),
      },
      {
        path: 'dashboard-client',
        loadComponent: () => import('./pages/dashboard/dashboard').then((c) => c.Dashboard),
      },
      {
        path: 'case-tracking',
        loadComponent: () =>
          import('./pages/case-tracking/case-tracking').then((c) => c.CaseTracking),
      },
      {
        path: 'lawyer-chat',
        loadComponent: () =>
          import('./pages/lawyer-chat/lawyer-chat').then((c) => c.LawyerChatComponent),
      },
      {
        path: 'upload-document',
        loadComponent: () =>
          import('./pages/upload-document/upload-document').then((c) => c.UploadDocument),
      },
      {
        path: 'lawyer-search',
        loadComponent: () =>
          import('./pages/search-lawyer/search-lawyer').then((c) => c.SearchLawyer),
      },
      {
        path: 'request-consultation',
        loadComponent: () =>
          import('./pages/request-consultation/request-consultation').then(
            (c) => c.RequestConsultationComponent,
          ),
      },
      {
        path: 'consultation-loading',
        loadComponent: () =>
          import('./pages/consultation-loading/consultation-loading').then(
            (c) => c.ConsultationLoading,
          ),
      },
      {
        path: 'lawyer-profile',
        loadComponent: () =>
          import('./pages/lawyer-profile/lawyer-profile').then((c) => c.LawyerProfile),
      },
      {

        path: 'profile',
        loadComponent: () => import('./pages/client-profile/client-profile').then((c) => c.ClientProfile),
      },
      {
        path: 'settings',
        loadComponent: () => import('./pages/client-settings/client-settings').then((c) => c.ClientSettings),
      },
      {
        path:'client-cases',
        loadComponent: () => import('./pages/client-case/client-case').then((c) => c.ClientCasesComponent),
      },
      {

        path: 'client-ai-chat',
        loadComponent: () =>
          import('./pages/client-ai-consultation/client-ai-consultation').then(
            (c) => c.ClientAiConsultation,
          ),
      },
      {
        path: 'client-profile',
        loadComponent: () =>
          import('./pages/client-profile/client-profile').then((c) => c.ClientProfile),
      },
      {
        path: 'client-cases',
        loadComponent: () =>
          import('./pages/client-case/client-case').then((c) => c.ClientCasesComponent),
      },
      {
        path: 'lawyer-profile/:id',
        loadComponent: () =>
          import('./pages/lawyer-profile/lawyer-profile').then((c) => c.LawyerProfile),
      },
      {
        path: 'request-consultation/:lawyerId',
        loadComponent: () =>
          import('./pages/request-consultation/request-consultation').then(
            (c) => c.RequestConsultationComponent,
          ),
      },

    ],
  },
];
