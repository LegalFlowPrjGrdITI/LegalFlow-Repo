export interface ExportDocumentRequest {
  documentTitle: string;
  sections: ExportSection[];
  format: 'pdf' | 'docx';
}

export interface ExportSection {
  title: string;
  fields: ExportField[];
}

export interface ExportField {
  label: string;
  values: string[];
}