import { Routes } from '@angular/router';
import { DocumentPreview } from './components/document-preview/document-preview';
import { ExportDocument } from './components/export-document/export-document';
import { MemoWriter } from './components/memo-writer/memo-writer';
import { SelectDraft } from './components/select-draft/select-draft';

export const legalCopilotRoutes: Routes = [
  {
    path: 'memo-writer/:templateId',
    component: MemoWriter,
  },
  {
    path: 'document-preview/:templateId',
    component: DocumentPreview,
  },
  {
    path: 'document-preview',
    component: DocumentPreview,
  },
  {
    path: 'document-export',
    component: ExportDocument,
  },
 
];
