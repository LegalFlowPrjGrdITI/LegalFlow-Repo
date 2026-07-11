export type TemplateFieldType =
  | 'text'        
  | 'date'         
  | 'textarea'     
  | 'dynamic-list'  
  | 'file';         

export interface TemplateFieldSchema {
  key: string;
  label: string;
  type: TemplateFieldType;
  placeholder?: string;
  required?: boolean;
}

export interface TemplateSection {
  title: string;
  fields: TemplateFieldSchema[];
  icon?: string;
}

export interface DocumentTemplateSchema {
  templateId: string;
  templateName: string;
  sections: TemplateSection[];
}
