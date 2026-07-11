import { DocumentTemplateSchema } from '../models/template-field.model';


export const DEFENSE_MEMO_TEMPLATE: DocumentTemplateSchema = {
  templateId: 'defense-memo',
  templateName: 'مذكرة دفاع',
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
      title: 'موضوع الدعوى',
       icon: 'lucideFileText',
      fields: [
        {
          key: 'caseSubject',
          label: 'وصف موضوع الدعوى',
          type: 'textarea',
          required: true,
          placeholder: 'إيه اللي المدعي بيطالب بيه بالتحديد؟',
        },
      ],
    },
    {
      title: 'الوقائع',
       icon: 'lucideList',
      fields: [
        {
          key: 'facts',
          label: 'وقائع القضية (كل واقعة عنصر مستقل، بالترتيب الزمني)',
          type: 'dynamic-list',
          required: true,
        },
      ],
    },
    {
      title: 'الدفوع',
      icon: 'lucideGavel',
      fields: [
        { key: 'formalDefenses', label: 'الدفوع الشكلية', type: 'dynamic-list' },
        { key: 'substantiveDefenses', label: 'الدفوع الموضوعية', type: 'dynamic-list' },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget', 
      fields: [
        { key: 'requests', label: 'طلبات المدعى عليه', type: 'dynamic-list', required: true },
      ],
    },
    {
      title: 'المستندات',
       icon: 'lucidePaperclip',
      fields: [
        { key: 'evidenceFiles', label: 'حافظة المستندات المرفقة', type: 'file' },
      ],
    },
  ],
};
