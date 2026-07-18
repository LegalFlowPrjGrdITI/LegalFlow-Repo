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
          validation: {
            minLength: 5,
            maxLength: 100,
          }
        },
        {
          key: 'court',
          label: 'المحكمة',
          type: 'text',
          required: true,
          placeholder: 'مثال: محكمة القاهرة الابتدائية - الدائرة المدنية السادسة',
          validation: {
            minLength: 5,
            maxLength: 150,
          },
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
        {
          key: 'plaintiffName',
          label: 'اسم المدعي وبياناته',
          type: 'text',
          required: true,
          validation: {
            minLength: 10,
            maxLength: 250,
          },
        },
        {
          key: 'defendantName',
          label: 'اسم المدعى عليه وبياناته',
          type: 'text',
          required: true,
          validation: {
            minLength: 10,
            maxLength: 250,
          },
        },
        {
          key: 'representative',
          label: 'مقدم المذكرة (المحامي وصفته)',
          type: 'text',
          required: true,
          validation: {
            minLength: 10,
            maxLength: 200,
          },
        },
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
          validation: {
            minLength: 20,
            maxLength: 2000,
          },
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
          validation: {
            minItemLength: 15,
          },
        },
      ],
    },
    {
      title: 'الدفوع',
      icon: 'lucideGavel',
      fields: [
        {
          key: 'formalDefenses',
          label: 'الدفوع الشكلية',
          type: 'dynamic-list',
          validation: {
            minItemLength: 15,
          },
        },
        {
          key: 'substantiveDefenses',
          label: 'الدفوع الموضوعية',
          type: 'dynamic-list',
          validation: {
            minItemLength: 15,
          },
        },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget',
      fields: [
        {
          key: 'requests',
          label: 'طلبات المدعى عليه',
          type: 'dynamic-list',
          required: true,
          validation: {
            minItemLength: 15,
          },
        },
      ],
    },
    // {
    //   title: 'المستندات',
    //   icon: 'lucidePaperclip',
    //   fields: [
    //     {
    //       key: 'evidenceFiles',
    //       label: 'حافظة المستندات المرفقة',
    //       type: 'file',
    //       validation: {
    //         maxFileSizeMB: 10, 
    //         allowedExtensions: ['pdf', 'docx', 'doc', 'png', 'jpg', 'jpeg'], 
    //       },
    //     },
    //   ],
    // },
  ],
};
