import { DocumentTemplateSchema } from '../models/template-field.model';
import { DEFENSE_MEMO_TEMPLATE } from './defense-memo.template';
import { LAWSUIT_TEMPLATE_SCHEMA } from './law-suit-template';
import { OBJECTION_TEMPLATE_SCHEMA } from './objection-template';
import { RESPONSE_MEMO_TEMPLATE } from './response-memo.template';
import { LEASE_AGREEMENT_TEMPLATE } from './lease-agreement.template';
import { EMPLOYMENT_CONTRACT_TEMPLATE} from './employment-contract-templete';



export const TEMPLATE_REGISTRY: Record<string, DocumentTemplateSchema> = {
  [DEFENSE_MEMO_TEMPLATE.templateId]: DEFENSE_MEMO_TEMPLATE,
  [RESPONSE_MEMO_TEMPLATE.templateId]: RESPONSE_MEMO_TEMPLATE,

  [LAWSUIT_TEMPLATE_SCHEMA.templateId]:LAWSUIT_TEMPLATE_SCHEMA,
  [OBJECTION_TEMPLATE_SCHEMA.templateId]:OBJECTION_TEMPLATE_SCHEMA,
  [LAWSUIT_TEMPLATE_SCHEMA.templateId]: LAWSUIT_TEMPLATE_SCHEMA,
  [OBJECTION_TEMPLATE_SCHEMA.templateId]: OBJECTION_TEMPLATE_SCHEMA,
  [EMPLOYMENT_CONTRACT_TEMPLATE.templateId]: EMPLOYMENT_CONTRACT_TEMPLATE,
  [LEASE_AGREEMENT_TEMPLATE.templateId]: LEASE_AGREEMENT_TEMPLATE,
};

export function getTemplateSchema(templateId: string): DocumentTemplateSchema | undefined {
  console.log(TEMPLATE_REGISTRY[templateId]);
  return TEMPLATE_REGISTRY[templateId];
}
