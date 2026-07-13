import { DocumentTemplateSchema } from '../models/template-field.model';


export const RESPONSE_MEMO_TEMPLATE: DocumentTemplateSchema = {
  templateId: 'response-memo',
  templateName: 'مذكرة رد (جواب)',
  sections: [
    {
      title: 'معلومات القضية',
      icon: 'lucideBriefcase',
      fields: [
        {
          key: 'caseNumber',
          label: 'رقم القضية',
          type: 'text',
          required: true,
          placeholder: 'مثال: 2024/123 مدني كلي جنوب القاهرة',
        },
        {
          key: 'court',
          label: 'المحكمة',
          type: 'text',
          required: true,
          placeholder: 'مثال: محكمة القاهرة الابتدائية - الدائرة المدنية السادسة',
        },
        {
          key: 'sessionDate',
          label: 'تاريخ الجلسة',
          type: 'date',
          required: true,
        },
      ],
    },
    {
      title: 'بيانات الخصوم',
      icon: 'lucideUsers',
      fields: [
        { key: 'plaintiffName', label: 'اسم المدعي وبياناته', type: 'text', required: true },
        { key: 'defendantName', label: 'اسم المدعى عليه وبياناته', type: 'text', required: true },
        { key: 'representative', label: 'مقدم المذكرة (المحامي وصفته)', type: 'text', required: true },
      ],
    },
    {
      title: 'موضوع الرد',
      icon: 'lucideFileText',
      fields: [
        {
          key: 'replyContext',
          label: 'ملخص مذكرة الدفاع المطلوب الرد عليها',
          type: 'textarea',
          required: true,
          placeholder: 'إيه أهم اللي قاله الخصم في مذكرته اللي محتاجة رد؟',
        },
      ],
    },
    {
      title: 'الرد على الدفوع الشكلية',
       icon: 'lucideGavel',
      fields: [
        {
          key: 'formalDefensesReply',
          label: 'الرد على كل دفع شكلي (كل رد عنصر مستقل)',
          type: 'dynamic-list',
        },
      ],
    },
    {
      title: 'الرد على الدفوع الموضوعية',
       icon: 'lucideGavel',
      fields: [
        {
          key: 'substantiveDefensesReply',
          label: 'الرد على كل دفع موضوعي (كل رد عنصر مستقل)',
          type: 'dynamic-list',
          required: true,
        },
      ],
    },
    {
      title: 'الرد على مستندات الخصم',
      icon: 'lucidePaperclip',
      fields: [
        {
          key: 'evidenceReply',
          label: 'الطعن في دلالة مستندات الخصم (لو موجود)',
          type: 'dynamic-list',
        },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget',
      fields: [
        { key: 'requests', label: 'طلبات المدعي', type: 'dynamic-list', required: true },
      ],
    },
    {
      title: 'المستندات',
      icon: 'lucidePaperclip',
      fields: [
        { key: 'supplementaryFiles', label: 'حافظة مستندات تكميلية', type: 'file' },
      ],
    },
  ],
};
