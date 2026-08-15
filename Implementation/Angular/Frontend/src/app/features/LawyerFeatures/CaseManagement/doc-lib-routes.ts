import { Routes } from '@angular/router';
import { CaseDocumentLibrary } from './case-document-library/case-document-library';
import { SemanticSearch } from './semantic-search/semantic-search';
import { DocumentUpload } from './upload-document/upload-document';

export const docLibRoutes: Routes = [
  {
    path: '',
    component: CaseDocumentLibrary,
  },
  {
    path: 'upload',
    component: DocumentUpload,
  },
  {
    path: 'search-for-case',
    component: SemanticSearch,
  },
];
