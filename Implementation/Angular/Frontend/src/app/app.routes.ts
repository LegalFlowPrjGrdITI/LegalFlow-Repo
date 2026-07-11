import { Routes } from '@angular/router';
import { authRoutes } from './features/auth/auth.routes';
import { legalCopilotRoutes } from './features/legal-copilot/legal-copilot.routes';


export const routes: Routes = [
    {
    path: 'auth',
    children: authRoutes
    },
    {
    path: 'legal-copilot',
    children: legalCopilotRoutes,
  },
];
