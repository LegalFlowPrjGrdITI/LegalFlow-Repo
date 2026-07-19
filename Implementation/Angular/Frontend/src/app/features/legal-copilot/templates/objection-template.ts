import { DocumentTemplateSchema } from "../models/template-field.model";

export const OBJECTION_TEMPLATE_SCHEMA: DocumentTemplateSchema = {
  templateId: 'objection',
  templateName: 'لائحة اعتراضية',
  sections: [
    {
      title: 'معلومات الحكم',
      icon: 'lucideGavel',
      fields: [
        { 
          key: 'caseNumber', 
          label: 'رقم القضية', 
          type: 'text', 
          required: true,
          validation: { minLength: 5, maxLength: 50 }
        },
        { 
          key: 'judgmentNumber', 
          label: 'رقم الحكم المطعون فيه', 
          type: 'text', 
          required: true,
          validation: { minLength: 3, maxLength: 50 }
        },
        { key: 'judgmentDate', label: 'تاريخ الحكم', type: 'date', required: true },
        { 
          key: 'issuingCourt', 
          label: 'المحكمة مصدرة الحكم', 
          type: 'text', 
          required: true,
          validation: { minLength: 5, maxLength: 150 }
        },
        { 
          key: 'circuit', 
          label: 'الدائرة / الدرجة', 
          type: 'text',
          validation: { maxLength: 100 }
        },
        { 
          key: 'judgmentType', 
          label: 'نوع الحكم', 
          type: 'text', 
          placeholder: 'ابتدائي / مستأنف / غيابي...',
          validation: { maxLength: 50 }
        },
      ],
    },
    {
      title: 'أطراف القضية',
      icon: 'lucideUsers',
      fields: [
        { 
          key: 'appellantName', 
          label: 'اسم المعترض (مقدم اللائحة)', 
          type: 'text', 
          required: true,
          validation: { minLength: 10, maxLength: 200 }
        },
        { 
          key: 'respondentName', 
          label: 'اسم المعترض ضده', 
          type: 'text', 
          required: true,
          validation: { minLength: 10, maxLength: 200 }
        },
        { 
          key: 'lawyerName', 
          label: 'المحامي الوكيل', 
          type: 'text',
          validation: { minLength: 10, maxLength: 150 }
        },
        { 
          key: 'powerOfAttorneyNumber', 
          label: 'رقم التوكيل (اختياري)', 
          type: 'text',
          validation: { maxLength: 50 }
        },
      ],
    },
    {
      title: 'موضوع الاعتراض',
      icon: 'lucideTarget',
      fields: [
        {
          key: 'objectionSubject',
          label: 'موضوع الاعتراض باختصار',
          type: 'textarea',
          placeholder: 'اعتراض على الحكم الصادر بإلزام المدعى عليه بسداد مبلغ...',
          required: true,
          validation: { minLength: 15, maxLength: 500 }
        },
      ],
    },
    {
      title: 'الوقائع',
      icon: 'lucideFileText',
      fields: [
        {
          key: 'facts',
          label: 'وقائع الدعوى وسير الإجراءات',
          type: 'textarea',
          placeholder: 'تلخيص الخلفية، الادعاءات، وما تم في الجلسات وصولاً للحكم الصادر...',
          required: true,
          validation: { minLength: 30, maxLength: 3000 }
        },
      ],
    },
    {
      title: 'أسباب الاعتراض',
      icon: 'lucideGavel',
      fields: [
        {
          key: 'objectionGrounds',
          label: 'أسباب ومستندات الاعتراض التفصيلية',
          type: 'dynamic-group-list',
          required: true,
          groupFields: [
            { 
              key: 'title', 
              label: 'عنوان السبب', 
              type: 'text', 
              placeholder: 'السبب الأول: الخطأ في تطبيق القانون',
              validation: { minLength: 5, maxLength: 150 }
            },
            { 
              key: 'reason', 
              label: 'وجه الاعتراض والنعيب', 
              type: 'text', 
              placeholder: 'مخالفة الحكم الثابت بالأوراق ومستندات الدفاع',
              validation: { minLength: 10, maxLength: 300 }
            },
            { 
              key: 'explanation', 
              label: 'الشرح والتفنيد القانوني والواقعي', 
              type: 'textarea', 
              placeholder: 'حيث أن محكمة أول درجة قد أغفلت المستند القانوني المتمثل في...',
              validation: { minLength: 20, maxLength: 2000 }
            },
            { 
              key: 'supportingArticles', 
              label: 'المواد النظامية الداعمة للسبب', 
              type: 'text', 
              placeholder: 'المادة 55 من نظام المرافعات الشرعية',
              validation: { maxLength: 150 }
            },
            { 
              key: 'relatedJudgments', 
              label: 'الأحكام أو المبادئ القضائية المؤيدة (اختياري)', 
              type: 'text',
              placeholder: 'قرار المحكمة العليا رقم...',
              validation: { maxLength: 250 }
            },
          ],
        },
      ],
    },
    {
      title: 'النصوص القانونية',
      icon: 'lucideList',
      fields: [
        {
          key: 'legalArticles',
          label: 'المواد القانونية والنظامية المستند إليها',
          type: 'dynamic-group-list',
          groupFields: [
            { 
              key: 'law', 
              label: 'اسم النظام / القانون', 
              type: 'text', 
              placeholder: 'نظام الإثبات / نظام المعاملات المدنية',
              validation: { minLength: 3, maxLength: 100 }
            },
            { 
              key: 'article', 
              label: 'رقم المادة أو الفقرة', 
              type: 'text', 
              placeholder: 'المادة 24 فقرة (ب)',
              validation: { minLength: 1, maxLength: 50 }
            },
            { 
              key: 'explanation', 
              label: 'منطوق أو نص المادة وشرح وجه الاستدلال بها', 
              type: 'textarea', 
              placeholder: 'تنص المادة على أنه... ووجه الاستدلال منها هو...',
              validation: { minLength: 10, maxLength: 1000 }
            },
          ],
        },
      ],
    },
    {
      title: 'السوابق القضائية (اختياري)',
      icon: 'lucideGavel',
      fields: [
        {
          key: 'precedents',
          label: 'الاسترشاد بالسوابق والمبادئ القضائية العليا',
          type: 'dynamic-group-list',
          groupFields: [
            { 
              key: 'court', 
              label: 'المحكمة المصدرة للمبدأ', 
              type: 'text', 
              placeholder: 'المحكمة العليا / محكمة الاستئناف بـ...',
              validation: { maxLength: 100 }
            },
            { 
              key: 'judgmentNumber', 
              label: 'رقم الحكم أو المبدأ المستند إليه', 
              type: 'text', 
              placeholder: 'رقم 789/ق وتاريخه...',
              validation: { maxLength: 100 }
            },
            { 
              key: 'date', 
              label: 'التاريخ', 
              type: 'text',
              validation: { maxLength: 50 }
            },
            { 
              key: 'citation', 
              label: 'وجه وجه الاستشهاد والمطابقة بالدعوى الحالية', 
              type: 'textarea', 
              placeholder: 'حيث قررت المحكمة في هذا الحكم أن... وهو ما ينطبق تماماً على حالتنا لأن...',
              validation: { minLength: 15, maxLength: 1500 }
            },
          ],
        },
      ],
    },
    {
      title: 'المرفقات',
      icon: 'lucidePaperclip',
      fields: [
        { 
          key: 'attachments', 
          label: 'حزمة المستندات المرفقة (نسخة الحكم، أدلة، مستندات جديدة)', 
          type: 'file',
          placeholder: 'ارفع ملف الحكم الصادر والتوكيلات والأدلة الجديدة',
          validation: {
            maxFileSizeMB: 20, // رفعناه لـ 20 ميجا عشان اللائحة الاعتراضية بتكون معاها نسخة الحكم الأصلي ومستندات كتير
            allowedExtensions: ['pdf', 'docx', 'doc', 'png', 'jpg', 'jpeg']
          }
        },
      ],
    },
    {
      title: 'الطلبات النهائية',
      icon: 'lucideTarget',
      fields: [
        {
          key: 'requestedRelief',
          label: 'الطلبات الختامية',
          type: 'textarea',
          placeholder: 'بناءً على ما تقدم نلتمس من فضيلتكم:\n١- قبول الاعتراض شكلاً لتقديمه في الميعاد.\n٢- وفي الموضوع: بنقض الحكم وإلغائه والقضاء مجدداً بـ...',
          required: true,
          validation: { minLength: 20, maxLength: 2000 }
        },
      ],
    },
  ],
};