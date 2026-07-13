export type TemplateFieldType =
  | 'text'        
  | 'date'         
  | 'textarea'     
  | 'dynamic-list'  
  | 'file'
  |'dynamic-group-list' ; //new        


// Defines one input inside a repeatable group row
export interface GroupSubField {
  key: string;
  label: string;
  type: 'text' | 'textarea';
  placeholder?: string;
  required?: boolean;
}

export interface TemplateFieldSchema {
  key: string;
  label: string;
  type: TemplateFieldType;
  placeholder?: string;
  required?: boolean;
  groupFields?: GroupSubField[];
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
