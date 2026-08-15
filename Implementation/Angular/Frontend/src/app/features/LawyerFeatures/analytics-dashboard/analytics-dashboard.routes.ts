import { Routes } from '@angular/router';
import { provideEchartsCore } from 'ngx-echarts';
import { echarts } from '../../../analytics-echarts';
import { DashboardShellComponent } from './components/dashboard-shell/dashboard-shell.component';

export const analyticsDashboardRoutes: Routes = [
  {
    path: '',
    component: DashboardShellComponent,
    providers: [provideEchartsCore({ echarts })],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./pages/overview/overview-page.component').then((m) => m.OverviewPageComponent),
      },
      {
        path: 'cases',
        loadComponent: () =>
          import('./pages/case-analysis/case-analysis-page.component').then(
            (m) => m.CaseAnalysisPageComponent,
          ),
      },
      {
        path: 'sessions',
        loadComponent: () =>
          import('./pages/sessions-analysis/sessions-analysis-page.component').then(
            (m) => m.SessionsAnalysisPageComponent,
          ),
      },
      {
        path: 'clients',
        loadComponent: () =>
          import('./pages/client-analysis/client-analysis-page.component').then(
            (m) => m.ClientAnalysisPageComponent,
          ),
      },
      {
        path: 'lawyers',
        loadComponent: () =>
          import('./pages/lawyer-analysis/lawyer-analysis-page.component').then(
            (m) => m.LawyerAnalysisPageComponent,
          ),
      },
      {
        path: 'lawyers/:lawyerName',
        loadComponent: () =>
          import('./pages/lawyer-profile/lawyer-profile-page.component').then(
            (m) => m.LawyerProfilePageComponent,
          ),
      },
      {
        path: 'clients/:clientName',
        loadComponent: () =>
          import('./pages/client-profile/client-profile-page.component').then(
            (m) => m.ClientProfilePageComponent,
          ),
      },
    ],
  },
];
