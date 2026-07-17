export interface DocumentPreviewModel {
  templateId: string;
  templateName: string;

  sections: PreviewSection[];
}

export interface PreviewSection {
  title: string;

  fields: PreviewField[];
}

export interface PreviewField {
  label: string;
  value: string;
}

export interface FieldSuggestion {
  key: string;

  originalText: string;

  suggestedText: string;

  supportingChunks: string[];

  accepted: boolean;
}
