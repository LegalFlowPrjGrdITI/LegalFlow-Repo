import { Routes } from '@angular/router';

export const consultationsRoutes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./components/consultation-list/consultation-list').then((m) => m.ConsultationList),
  },
  {
    path: 'request/:lawyerId',
    loadComponent: () =>
      import('./components/request-consultation/request-consultation').then(
        (m) => m.RequestConsultation,
      ),
  },
  {
    path: 'fees',
    loadComponent: () =>
      import('./components/consultation-fees/consultation-fees').then((m) => m.ConsultationFees),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./components/consultation-detail/consultation-detail').then(
        (m) => m.ConsultationDetail,
      ),
  },
  {
    path: 'fees',
    loadComponent: () =>
      import('./components/consultation-fees/consultation-fees').then((m) => m.ConsultationFees),
  },
  {
    path: 'loading',
    loadComponent: () =>
      import('./components/consultation-loading/consultation-loading').then(
        (m) => m.ConsultationLoading,
      ),
  },
];
