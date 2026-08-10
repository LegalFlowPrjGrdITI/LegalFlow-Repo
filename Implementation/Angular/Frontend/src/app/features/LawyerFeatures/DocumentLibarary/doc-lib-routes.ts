import { Routes } from '@angular/router';
import { DocumentUpload } from './upload-document/upload-document';

export const docLibRoutes: Routes = [
  {
    path: 'upload',
    component: DocumentUpload,
  },
];
