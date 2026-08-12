import { Routes } from '@angular/router';
import { IssueDetailComponent } from './issue-details/issue-details';
import { DocumentUploadComponent } from './document-upload/document-upload';

export const ocrRoutes: Routes = [
  {
    path: '',
    component: DocumentUploadComponent
  },
  {
    path: 'issue-detail',
    component: IssueDetailComponent
  }
];