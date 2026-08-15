import { Routes } from '@angular/router';

import { ClientLayout } from './layouts/client-layout/client-layout';

export const CLIENT_ROUTES: Routes = [
  {
    path: '',
    component: ClientLayout,

    children: [

      // =====================================================
      // CONSULTATIONS
      // =====================================================

      {
        path: 'consultations',
        loadComponent: () =>
          import('./pages/consultation-list/consultation-list')
            .then(c => c.ConsultationListComponent),
      },


      // =====================================================
      // CLIENT DASHBOARD
      // =====================================================

      {
        path: 'dashboard-client',
        loadComponent: () =>
          import('./pages/dashboard/dashboard')
            .then(c => c.Dashboard),
      },


      // =====================================================
      // LAWYER CHAT
      // =====================================================

      {
        path: 'lawyer-chat',
        loadComponent: () =>
          import('./pages/lawyer-chat/lawyer-chat')
            .then(c => c.LawyerChatComponent),
      },


      // =====================================================
      // UPLOAD DOCUMENT
      // =====================================================

      {
        path: 'upload-document',
        loadComponent: () =>
          import('./pages/upload-document/upload-document')
            .then(c => c.UploadDocument),
      },


      // =====================================================
      // LAWYER SEARCH
      // =====================================================

      {
        path: 'lawyer-search',
        loadComponent: () =>
          import('./pages/search-lawyer/search-lawyer')
            .then(c => c.SearchLawyer),
      },


      // =====================================================
      // LAWYER PROFILE
      // =====================================================

      {
        path: 'lawyer-profile/:id',
        loadComponent: () =>
          import('./pages/lawyer-profile/lawyer-profile')
            .then(c => c.LawyerProfile),
      },


      // =====================================================
      // REQUEST CONSULTATION
      // =====================================================

      {
        path: 'request-consultation',
        loadComponent: () =>
          import('./pages/request-consultation/request-consultation')
            .then(c => c.RequestConsultationComponent),
      },

      {
        path: 'request-consultation/:lawyerId',
        loadComponent: () =>
          import('./pages/request-consultation/request-consultation')
            .then(c => c.RequestConsultationComponent),
      },


      // =====================================================
      // CONSULTATION LOADING
      // =====================================================

      {
        path: 'consultation-loading',
        loadComponent: () =>
          import('./pages/consultation-loading/consultation-loading')
            .then(c => c.ConsultationLoading),
      },


      // =====================================================
      // CLIENT PROFILE
      // =====================================================

      {
        path: 'profile',
        loadComponent: () =>
          import('./pages/client-profile/client-profile')
            .then(c => c.ClientProfile),
      },

      {
        path: 'client-profile',
        loadComponent: () =>
          import('./pages/client-profile/client-profile')
            .then(c => c.ClientProfile),
      },


      // =====================================================
      // CLIENT SETTINGS
      // =====================================================

      {
        path: 'settings',
        loadComponent: () =>
          import('./pages/client-settings/client-settings')
            .then(c => c.ClientSettings),
      },


      // =====================================================
      // CLIENT CASES
      // =====================================================

      {
        path: 'client-cases',
        loadComponent: () =>
          import('./pages/client-case/client-case')
            .then(c => c.ClientCasesComponent),
      },


      // =====================================================
      // CLIENT CASE DETAILS
      // =====================================================

      {
        path: 'client-cases/:caseId',
        loadComponent: () =>
          import('./pages/client-case-details/client-case-details')
            .then(c => c.ClientCaseDetailsComponent),
      },


      // =====================================================
      // CLIENT AI CHAT
      // =====================================================

      {
        path: 'client-ai-chat',
        loadComponent: () =>
          import('./pages/client-ai-consultation/client-ai-consultation')
            .then(c => c.ClientAiConsultation),
      },

      // =====================================================
      // Subscriptions
      // =====================================================
      {
        path: 'subscription',
        loadComponent: () =>
          import('../client/subscription/components/client-subscription/client-subscription')
            .then(m => m.ClientSubscriptionComponent)
      }

    ],
  },
];