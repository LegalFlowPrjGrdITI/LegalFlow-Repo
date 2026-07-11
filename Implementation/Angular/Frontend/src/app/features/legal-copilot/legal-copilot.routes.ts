import { Routes } from '@angular/router';
import { MemoWriter } from './components/memo-writer/memo-writer';

export const legalCopilotRoutes: Routes = [
  {
    path: 'memo-writer/:templateId',
    component: MemoWriter,
  },
];