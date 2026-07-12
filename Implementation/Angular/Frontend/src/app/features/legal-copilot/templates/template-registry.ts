import { DocumentTemplateSchema } from '../models/template-field.model';
import { DEFENSE_MEMO_TEMPLATE } from './defense-memo.template';
import { RESPONSE_MEMO_TEMPLATE } from './response-memo.template';


export const TEMPLATE_REGISTRY: Record<string, DocumentTemplateSchema> = {
  [DEFENSE_MEMO_TEMPLATE.templateId]: DEFENSE_MEMO_TEMPLATE,
  [RESPONSE_MEMO_TEMPLATE.templateId]: RESPONSE_MEMO_TEMPLATE,
  };

export function getTemplateSchema(templateId: string): DocumentTemplateSchema | undefined {
  return TEMPLATE_REGISTRY[templateId];
}
