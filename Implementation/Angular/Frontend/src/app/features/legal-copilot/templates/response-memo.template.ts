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
          validation: { minLength: 5, maxLength: 100 }
        },
        {
          key: 'court',
          label: 'المحكمة',
          type: 'text',
          required: true,
          placeholder: 'مثال: محكمة القاهرة الابتدائية - الدائرة المدنية السادسة',
          validation: { minLength: 5, maxLength: 150 }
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
          validation: { minLength: 10, maxLength: 250 }
        },
        { 
          key: 'defendantName', 
          label: 'اسم المدعى عليه وبياناته', 
          type: 'text', 
          required: true,
          validation: { minLength: 10, maxLength: 250 }
        },
        { 
          key: 'representative', 
          label: 'مقدم المذكرة (المحامي وصفته)', 
          type: 'text', 
          required: true,
          validation: { minLength: 10, maxLength: 150 }
        },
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
          validation: { minLength: 15, maxLength: 2000 }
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
          validation: { minItemLength: 10 }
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
          validation: { minItemLength: 15 }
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
          validation: { minItemLength: 10 }
        },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget',
      fields: [
        { 
          key: 'requests', 
          label: 'طلبات مقدم المذكرة الختامية', 
          type: 'dynamic-list', 
          required: true,
          validation: { minItemLength: 10 }
        },
      ],
    },
    // {
    //   title: 'المستندات',
    //   icon: 'lucidePaperclip',
    //   fields: [
    //     { 
    //       key: 'supplementaryFiles', 
    //       label: 'حافظة مستندات تكميلية', 
    //       type: 'file',
    //       placeholder: 'ارفع حوافظ المستندات المؤيدة لردك المكتوب',
    //       validation: {
    //         maxFileSizeMB: 15,
    //         allowedExtensions: ['pdf', 'png', 'jpg', 'jpeg', 'docx']
    //       }
    //     },
    //   ],
    // },
  ],
};