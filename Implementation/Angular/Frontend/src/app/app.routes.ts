import { Component } from '@angular/core';
import { Routes } from '@angular/router';
import { casesRoutes } from '../app/features/cases/cases.routes';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { adminRoutes } from './features/AdminFeatures/documents.routes';
import { authRoutes } from './features/auth/auth.routes';
import { Login } from './features/auth/components/login/login';
import { dashboardRoutes } from './features/LawyerFeatures/dashboard/dashboard.routes';
import { documentsRoutes } from './features/LawyerFeatures/documents/documents.routes';
import { lawyerChatAIRoutes } from './features/LawyerFeatures/LawyerChatAI/lawyerchatai.routes';
import { consultationsRoutes } from './features/consultations/consultations.routes';
import { ocrRoutes } from './features/LawyerFeatures/OCR/ocr-routes';
import { legalCopilotRoutes } from './features/legal-copilot/legal-copilot.routes';
import { NotificationsPageComponent } from './features/notifications/pages/notifications-page/notifications-page';
import { sessionsRoutes } from './features/sessions/sessions.routes';
import { SettingsComponent } from './features/settings/components/settings';
import { LandingPageComponent } from './pages/landing-page/landing-page.component';
import { AdminLayout } from './shared/components/admin-layout/admin-layout';
import { DashboardLayout } from './shared/components/dashboard-layout/dashboard-layout';
import { notificationsRoutes } from './features/notifications/notifications.routes';
import { LawyerSubscriptionComponent } from './features/LawyerFeatures/subscription/components/lawyer-subscription.component';
import { docLibRoutes } from './features/LawyerFeatures/CaseManagement/doc-lib-routes';

export const routes: Routes = [
  {
    path: '',
    component: LandingPageComponent,
    // canActivate: [guestGuard]
  },
  {
    path: 'auth',
    children: authRoutes,
  },
  {
    path: 'login',
    component: Login,
  },

  // Laywer Dashboard
  {
    path: 'lawyer',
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
        path: 'cases',
        children: casesRoutes,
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
        path: 'notifications',
        component: NotificationsPageComponent,
      },
      {
        path: 'ocr',
        children: ocrRoutes,
      },
      {
        path: 'settings',
        component: SettingsComponent,
      },
      {
        path: 'lawyer-chat',
        loadComponent: () =>
          import('./features/LawyerChatClient/pages/lawyer-chat').then(
            (c) => c.LawyerChat,
          ),
      },
       
      {
        path: 'settings',
        component: SettingsComponent,
      },
      {
        path: 'docLib',
        children: docLibRoutes,
      },
      {
        path: 'sub-lawyers',
        loadComponent: () =>
          import('./features/LawyerFeatures/sub-lawyers/components/sub-lawyers-management/sub-lawyers-management').then(
            (m) => m.SubLawyersManagement,
          ),
      },
      { path: 'consultations', children: consultationsRoutes },
      {
        path: 'subscription',
        component: LawyerSubscriptionComponent
        // loadComponent: () =>
        //   import('./features/LawyerFeatures/subscription/components/lawyer-subscription.component')
        //     .then((m) => m.LawyerSubscriptionComponent),
      },
{
        path: 'reports',
        loadChildren: () =>
          import('./features/LawyerFeatures/reports/reports.routes').then((m) => m.reportsRoutes),
      },
      {
        path: 'analytics',
        loadChildren: () =>
          import('./features/LawyerFeatures/analytics-dashboard/analytics-dashboard.routes').then(
            (m) => m.analyticsDashboardRoutes,
          ),
      },
    ],
  },

  // Admin Dashboard

  {
    path: 'admin',
    component: AdminLayout,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin'],
    },
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },

      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/admin/components/admin-dashboard/admin-dashboard').then(
            (m) => m.AdminDashboard,
          ),
      },

      {
        path: 'users',

        loadComponent: () =>
          import('./features/admin/components/users-management/users-management').then(
            (m) => m.UsersManagement,
          ),
      },

      {
        path: 'users/:id',

        loadComponent: () =>
          import('./features/admin/components/user-details/user-details').then(
            (m) => m.UserDetails,
          ),
      },

      {
        path: 'users/edit/:id',

        loadComponent: () =>
          import('./features/admin/components/edit-user/edit-user').then((m) => m.EditUser),
      },

      {
        path: 'upload-law-file',

        loadComponent: () =>
          import('./features/admin/components/upload-law-file/upload-law-file').then(
            (m) => m.UploadLawFile,
          ),
      },

      {
        path: 'law-files',
        loadComponent: () =>
          import('./features/admin/components/law-files-management/law-files-management').then(
            (m) => m.LawFilesManagement,
          ),
      },
      {
        path: 'lawyers-management',
        loadComponent: () =>
          import('./features/admin/components/lawyer-management/lawyer-management').then(
            (m) => m.LawyersManagement,
          ),
      },
      {
        path: 'lawyers/:id',
        loadComponent: () =>
          import('./features/admin/components/lawyer-details/lawyer-details').then(
            (m) => m.LawyerDetailsComponent,
          ),
      },
    ],
  },

  {
    path: 'admin',
    children: adminRoutes,
  },

  {
    path: 'cases',
    loadChildren: () => import('../app/features/cases/cases.routes').then((m) => m.casesRoutes),
  },

  {
    path: 'client',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Client'],
    },
    loadChildren: () => import('./features/client/client.routes').then((m) => m.CLIENT_ROUTES),
  },

  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
  {
    path: '**',
    redirectTo: '',
  },
  {
    path: 'case',
    loadChildren: () => import('./features/cases/cases.routes').then((m) => m.casesRoutes),
  },
];
