import { Routes } from '@angular/router';
import { UploadDocument } from '../client/pages/upload-document/upload-document';

export const docLibRoutes: Routes = [
  {
    path: 'upload',
    component: UploadDocument,
  },
];
