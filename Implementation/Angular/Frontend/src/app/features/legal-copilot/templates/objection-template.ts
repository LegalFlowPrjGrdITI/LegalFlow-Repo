
import { DocumentTemplateSchema } from "../models/template-field.model";

export const OBJECTION_TEMPLATE_SCHEMA: DocumentTemplateSchema = {
  templateId: 'objection',
  templateName: 'لائحة اعتراضية',
  sections: [
    {
      title: 'معلومات الحكم',
      icon: 'lucideGavel',
      fields: [
        { key: 'caseNumber', label: 'رقم القضية', type: 'text', required: true },
        { key: 'judgmentNumber', label: 'رقم الحكم', type: 'text', required: true },
        { key: 'judgmentDate', label: 'تاريخ الحكم', type: 'date', required: true },
        { key: 'issuingCourt', label: 'المحكمة مصدرة الحكم', type: 'text', required: true },
        { key: 'circuit', label: 'الدائرة / الدرجة', type: 'text' },
        { key: 'judgmentType', label: 'نوع الحكم', type: 'text', placeholder: 'نهائي / ابتدائي' },
      ],
    },
    {
      title: 'أطراف القضية',
      icon: 'lucideUsers',
      fields: [
        { key: 'appellantName', label: 'المعترض', type: 'text', required: true },
        { key: 'respondentName', label: 'المعترض ضده', type: 'text', required: true },
        { key: 'lawyerName', label: 'المحامي', type: 'text' },
        { key: 'powerOfAttorneyNumber', label: 'رقم التوكيل (اختياري)', type: 'text' },
      ],
    },
    {
      title: 'موضوع الاعتراض',
      icon: 'lucideTarget',
      fields: [
        {
          key: 'objectionSubject',
          label: 'موضوع الاعتراض',
          type: 'textarea',
          placeholder: 'اعتراض على الحكم الصادر بإلزام المدعى عليه بسداد مبلغ...',
          required: true,
        },
      ],
    },
    {
      title: 'الوقائع',
      icon: 'lucideFileText',
      fields: [
        {
          key: 'facts',
          label: 'الوقائع',
          type: 'textarea',
          placeholder: 'الخلفية، الادعاءات، سير الإجراءات، الحكم الصادر...',
          required: true,
        },
      ],
    },
    {
      title: 'أسباب الاعتراض',
      icon: 'lucideGavel',
      fields: [
        {
          key: 'objectionGrounds',
          label: 'سبب الاعتراض',
          type: 'dynamic-group-list',
          required: true,
          groupFields: [
            { key: 'title', label: 'عنوان السبب', type: 'text', placeholder: 'السبب الأول' },
            { key: 'reason', label: 'سبب الاعتراض', type: 'text', placeholder: 'مخالفة الحكم للنظام' },
            { key: 'explanation', label: 'الشرح', type: 'textarea', placeholder: 'شرح تفصيلي للسبب...' },
            { key: 'supportingArticles', label: 'المواد النظامية الداعمة', type: 'text', placeholder: 'المادة 55' },
            { key: 'relatedJudgments', label: 'الأحكام القضائية (اختياري)', type: 'text' },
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
          label: 'المادة القانونية',
          type: 'dynamic-group-list',
          groupFields: [
            { key: 'law', label: 'القانون', type: 'text' },
            { key: 'article', label: 'المادة', type: 'text' },
            { key: 'explanation', label: 'الشرح', type: 'textarea' },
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
          label: 'السابقة القضائية',
          type: 'dynamic-group-list',
          groupFields: [
            { key: 'court', label: 'المحكمة', type: 'text' },
            { key: 'judgmentNumber', label: 'رقم الحكم', type: 'text' },
            { key: 'date', label: 'التاريخ', type: 'text' },
            { key: 'citation', label: 'سبب الاستشهاد', type: 'textarea' },
          ],
        },
      ],
    },
    {
      title: 'المرفقات',
      icon: 'lucidePaperclip',
      fields: [
        { key: 'attachments', label: 'الحكم، العقود، الفواتير، الأدلة، الصور', type: 'file' },
      ],
    },
    {
      title: 'الطلبات',
      icon: 'lucideTarget',
      fields: [
        {
          key: 'requestedRelief',
          label: 'الطلبات',
          type: 'textarea',
          placeholder: 'نلتمس من المحكمة:\n- قبول الاعتراض شكلاً.\n- نقض الحكم.\n- إعادة نظر الدعوى.',
          required: true,
        },
      ],
    },
  ],
};