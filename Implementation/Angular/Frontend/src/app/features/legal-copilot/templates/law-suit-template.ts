import { DocumentTemplateSchema } from "../models/template-field.model";

export const LAWSUIT_TEMPLATE_SCHEMA: DocumentTemplateSchema = {
  templateId: 'lawsuit',
  templateName: 'دعوى قضائية',
  sections: [
    {
      title: 'معلومات القضية',
      icon: 'lucideBriefcase',
      fields: [
        { 
          key: 'caseNumber', 
          label: 'رقم القضية', 
          type: 'text', 
          placeholder: 'مثال: 2026/12345 مدني كلي', 
          required: true,
          validation: { minLength: 5, maxLength: 50 }
        },
        { 
          key: 'courtName', 
          label: 'اسم المحكمة', 
          type: 'text', 
          placeholder: 'المحكمة العامة بـ...', 
          required: true,
          validation: { minLength: 5, maxLength: 150 }
        },
        { key: 'sessionDate', label: 'تاريخ الجلسة', type: 'date' },
        { 
          key: 'caseType', 
          label: 'نوع القضية', 
          type: 'text', 
          placeholder: 'مدنية / تجارية / عمالية...',
          validation: { maxLength: 50 }
        },
        { 
          key: 'circuit', 
          label: 'الدائرة', 
          type: 'text', 
          placeholder: 'الدائرة التجارية الأولى',
          validation: { maxLength: 100 }
        },
      ],
    },
    {
      title: 'أطراف القضية',
      icon: 'lucideUsers',
      fields: [
        { 
          key: 'plaintiffName', 
          label: 'اسم المدعي', 
          type: 'text', 
          required: true,
          validation: { minLength: 10, maxLength: 200 }
        },
        { 
          key: 'defendantName', 
          label: 'اسم المدعى عليه', 
          type: 'text', 
          required: true,
          validation: { minLength: 10, maxLength: 200 }
        },
        { 
          key: 'lawyerName', 
          label: 'المحامي الممثل', 
          type: 'text',
          validation: { minLength: 10, maxLength: 150 }
        },
      ],
    },
    {
      title: 'موضوع الدعوى',
      icon: 'lucideTarget',
      fields: [
        { 
          key: 'subject', 
          label: 'موضوع الدعوى', 
          type: 'textarea', 
          placeholder: 'مطالبة مالية ناشئة عن عقد توريد...', 
          required: true,
          validation: { minLength: 15, maxLength: 1000 }
        },
      ],
    },
    {
      title: 'وقائع الدعوى',
      icon: 'lucideFileText',
      fields: [
        { 
          key: 'facts', 
          label: 'الوقائع', 
          type: 'textarea', 
          placeholder: 'اكتب الوقائع بالتسلسل الزمني...', 
          required: true,
          validation: { minLength: 30, maxLength: 3000 }
        },
      ],
    },
    {
      title: 'الأسانيد النظامية',
      icon: 'lucideGavel',
      fields: [
        { 
          key: 'legalGrounds', 
          label: 'الأسانيد النظامية', 
          type: 'dynamic-list',
          validation: { minItemLength: 10 }
        },
      ],
    },
    {
      title: 'النصوص القانونية',
      icon: 'lucideList',
      fields: [
        { 
          key: 'legalArticles', 
          label: 'المواد القانونية المستند إليها', 
          type: 'dynamic-list',
          validation: { minItemLength: 5 }
        },
      ],
    },
    {
      title: 'السوابق القضائية',
      icon: 'lucideGavel',
      fields: [
        { 
          key: 'precedents', 
          label: 'الأحكام والسوابق القضائية', 
          type: 'dynamic-list',
          validation: { minItemLength: 15 }
        },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget',
      fields: [
        { 
          key: 'requests', 
          label: 'الطلبات', 
          type: 'textarea', 
          placeholder: '- إلزام المدعى عليه بسداد المبلغ...', 
          required: true,
          validation: { minLength: 20, maxLength: 2000 }
        },
      ],
    },
    {
      title: 'المرفقات',
      icon: 'lucidePaperclip',
      fields: [
        { 
          key: 'attachments', 
          label: 'مستندات وأدلة الدعوى', 
          type: 'file',
          placeholder: 'ارفع عقود، توكيلات، أو تقارير الخبراء المرفقة بجودة عالية',
          validation: {
            maxFileSizeMB: 15,
            allowedExtensions: ['pdf', 'docx', 'doc', 'png', 'jpg', 'jpeg']
          }
        },
      ],
    },
  ],
};