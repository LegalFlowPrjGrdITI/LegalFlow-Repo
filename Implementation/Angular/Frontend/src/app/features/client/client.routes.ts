import { Routes } from '@angular/router';
import { ClientLayout } from './layouts/client-layout/client-layout';

export const CLIENT_ROUTES: Routes = [
  {
    path: '',
    component: ClientLayout, // ✅ تم إضافة Layout الرئيسي كأب لجميع الصفحات
    children: [
      // =========================
      // DASHBOARD
      // =========================
      {
        path: 'dashboard-client',
        loadComponent: () => import('./pages/dashboard/dashboard').then((c) => c.Dashboard),
      },

      // =========================
      // LAWYER CHAT
      // =========================
      {
        path: 'lawyer-chat',
        loadComponent: () =>
          import('./pages/lawyer-chat/lawyer-chat').then((c) => c.LawyerChatComponent),
      },

      // =========================
      // UPLOAD DOCUMENT
      // =========================
      {
        path: 'upload-document',
        loadComponent: () =>
          import('./pages/upload-document/upload-document').then((c) => c.UploadDocument),
      },

      // =========================
      // LAWYER SEARCH
      // =========================
      {
        path: 'lawyer-search',
        loadComponent: () =>
          import('./pages/search-lawyer/search-lawyer').then((c) => c.SearchLawyer),
      },

      // =========================
      // REQUEST CONSULTATION
      // =========================
      {
        path: 'request-consultation',
        loadComponent: () =>
          import('./pages/request-consultation/request-consultation').then(
            (c) => c.RequestConsultation,
          ),
      },

      // =========================
      // CONSULTATION LOADING
      // =========================
      {
        path: 'consultation-loading',
        loadComponent: () =>
          import('./pages/consultation-loading/consultation-loading').then(
            (c) => c.ConsultationLoading,
          ),
      },

      // =========================
      // LAWYER PROFILE
      // =========================
      {
        path: 'lawyer-profile/:lawyerId',
        loadComponent: () =>
          import('./pages/lawyer-profile/lawyer-profile').then((c) => c.LawyerProfile),
      },

      // =========================
      // CLIENT AI CHAT
      // =========================
      {
        path: 'client-ai-chat',
        loadComponent: () =>
          import('./pages/client-ai-consultation/client-ai-consultation').then(
            (c) => c.ClientAiConsultation,
          ),
      },

      // =========================
      // CLIENT PROFILE
      // =========================
      {
        path: 'client-profile',
        loadComponent: () =>
          import('./pages/client-profile/client-profile').then((c) => c.ClientProfile),
      },

      // =========================
      // CLIENT CASES
      // =========================
      {
        path: 'client-cases',
        loadComponent: () =>
          import('./pages/client-case/client-case').then((c) => c.ClientCasesComponent),
      },

      // =========================
      // CLIENT CASE DETAILS
      // =========================
      {
        path: 'client-cases/:caseId',
        loadComponent: () =>
          import('./pages/client-case-details/client-case-details').then(
            (c) => c.ClientCaseDetailsComponent,
          ),
      },
    ],
  },
];
