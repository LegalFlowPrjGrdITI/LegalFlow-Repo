export type TemplateFieldType =
  | 'text'        
  | 'date'         
  | 'textarea' 
  | 'number'    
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
  validation?: TemplateFieldValidation;
}
export interface TemplateFieldValidation {
  minLength?: number;
  maxLength?: number;
  min?: number;
  max?: number;
  pattern?: string;
  patternErrorMessage?: string;
  maxFileSizeMB?: number;
  allowedExtensions?: string[];
  minItemLength?: number;
}

export interface TemplateFieldSchema {
  key: string;
  label: string;
  type: TemplateFieldType;
  placeholder?: string;
  required?: boolean;
  validation?: TemplateFieldValidation;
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
