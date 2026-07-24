import { AiDrafting } from './components/ai-drafting/ai-drafting';
import { Routes } from '@angular/router';
import { DocumentLibrary } from '../document-library/Component/document-library';

export const documentsRoutes: Routes = [
  {
    path: '',
    component: AiDrafting
  },
  {
    path: 'document-library',
    component: DocumentLibrary
  }
];
