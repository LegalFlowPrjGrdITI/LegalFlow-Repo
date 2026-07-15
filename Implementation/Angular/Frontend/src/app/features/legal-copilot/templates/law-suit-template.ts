
import { DocumentTemplateSchema } from "../models/template-field.model";


export const LAWSUIT_TEMPLATE_SCHEMA: DocumentTemplateSchema = {
  templateId: 'lawsuit',
  templateName: 'دعوى قضائية',
  sections: [
    {
      title: 'معلومات القضية',
      icon: 'lucideBriefcase',
      fields: [
        { key: 'caseNumber', label: 'رقم القضية', type: 'text', placeholder: 'مثال: 1447/12345', required: true },
        { key: 'courtName', label: 'اسم المحكمة', type: 'text', placeholder: 'المحكمة العامة بـ...', required: true },
        { key: 'sessionDate', label: 'تاريخ الجلسة', type: 'date' },
        { key: 'caseType', label: 'نوع القضية', type: 'text', placeholder: 'مدنية / تجارية / عمالية...' },
        { key: 'circuit', label: 'الدائرة', type: 'text', placeholder: 'الدائرة التجارية الأولى' },
      ],
    },
    {
      title: 'أطراف القضية',
      icon: 'lucideUsers',
      fields: [
        { key: 'plaintiffName', label: 'اسم المدعي', type: 'text', required: true },
        { key: 'defendantName', label: 'اسم المدعى عليه', type: 'text', required: true },
        { key: 'lawyerName', label: 'المحامي الممثل', type: 'text' },
      ],
    },
    {
      title: 'موضوع الدعوى',
      icon: 'lucideTarget',
      fields: [
        { key: 'subject', label: 'موضوع الدعوى', type: 'textarea', placeholder: 'مطالبة مالية ناشئة عن عقد توريد...', required: true },
      ],
    },
    {
      title: 'وقائع الدعوى',
      icon: 'lucideFileText',
      fields: [
        { key: 'facts', label: 'الوقائع', type: 'textarea', placeholder: 'اكتب الوقائع بالتسلسل الزمني...', required: true },
      ],
    },
    {
      title: 'الأسانيد النظامية',
      icon: 'lucideGavel',
      fields: [
        { key: 'legalGrounds', label: 'الأسانيد النظامية', type: 'dynamic-list' },
      ],
    },
    {
      title: 'النصوص القانونية',
      icon: 'lucideList',
      fields: [
        { key: 'legalArticles', label: 'المواد القانونية المستند إليها', type: 'dynamic-list' },
      ],
    },
    {
      title: 'السوابق القضائية',
      icon: 'lucideGavel',
      fields: [
        { key: 'precedents', label: 'الأحكام والسوابق القضائية', type: 'dynamic-list' },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget',
      fields: [
        { key: 'requests', label: 'الطلبات', type: 'textarea', placeholder: '- إلزام المدعى عليه بسداد المبلغ...', required: true },
      ],
    },
    {
      title: 'المرفقات',
      icon: 'lucidePaperclip',
      fields: [
        { key: 'attachments', label: 'مستندات وأدلة الدعوى', type: 'file' },
      ],
    },
  ],
};