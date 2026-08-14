import { DocumentTemplateSchema } from '../models/template-field.model';

export const LEASE_AGREEMENT_TEMPLATE: DocumentTemplateSchema = {
  templateId: 'lease-agreement',
  templateName: 'عقد إيجار',
  sections: [
    {
      title: 'بيانات المؤجر',
      icon: 'lucideUser',
      fields: [
        {
          key: 'landlordName',
          label: 'اسم المؤجر',
          type: 'text',

          required: true,
          validation: { minLength: 10, maxLength: 150 },
        },
        {
          key: 'landlordNationalId',
          label: 'الرقم القومي للمؤجر',

          type: 'number',
          required: true,
          placeholder: 'أدخل 14 رقمًا بالإنجليزية',
          validation: {
            pattern: '^[0-9]{14}$',
            patternErrorMessage: 'الرقم القومي يجب أن يتكون من 14 رقمًا فقط',
          },
        },
        {
          key: 'landlordAddress',
          label: 'عنوان المؤجر',
          type: 'textarea',
          required: true,
          validation: { minLength: 10, maxLength: 300 },
        },
      ],
    },

    {
      title: 'بيانات المستأجر',
      icon: 'lucideUserRound',
      fields: [
        {
          key: 'tenantName',
          label: 'اسم المستأجر',
          type: 'text',
          required: true,
          validation: { minLength: 10, maxLength: 150 },
        },
        {
          key: 'tenantNationalId',
          label: 'الرقم القومي للمستأجر',

          required: true,
          type: 'number',

          placeholder: 'أدخل 14 رقمًا بالإنجليزية',
          validation: {
            pattern: '^[0-9]{14}$',
            patternErrorMessage: 'الرقم القومي يجب أن يتكون من 14 رقمًا فقط',
          },
        },
        {
          key: 'tenantAddress',
          label: 'عنوان المستأجر',
          type: 'textarea',
          required: true,
          validation: { minLength: 10, maxLength: 300 },
        },
      ],
    },

    {
      title: 'بيانات العقار',
      icon: 'lucideHouse',
      fields: [
        {
          key: 'propertyAddress',

          label: 'عنوان العقار بالتفصيل',
          type: 'textarea',
          required: true,
          validation: { minLength: 15, maxLength: 400 },
        },
        {
          key: 'propertyType',
          label: 'نوع العقار',
          type: 'text',
          required: true,
          placeholder: 'شقة، فيلا، محل، مكتب...',
        },
        {
          key: 'propertyDescription',
          label: 'وصف العقار',
          type: 'textarea',
          placeholder: 'شقة، فيلا، محل، مكتب...',
          validation: { maxLength: 500 },
        },
        {
          key: 'propertyDescription',
          label: 'وصف العقار ومشتملاته',
          type: 'textarea',
          validation: { maxLength: 1000 },
        },
      ],
    },

    {
      title: 'مدة الإيجار',
      icon: 'lucideCalendar',
      fields: [
        {
          key: 'leaseStartDate',
          label: 'تاريخ بداية الإيجار',
          type: 'date',
          required: true,
        },
        {
          key: 'leaseEndDate',
          label: 'تاريخ نهاية الإيجار',
          type: 'date',
          required: true,
        },
      ],
    },

    {
      title: 'القيمة الإيجارية',
      icon: 'lucideWallet',
      fields: [
        {
          key: 'monthlyRent',
          label: 'قيمة الإيجار الشهري',
          type: 'text',
          required: true,
          validation: { min: 0 },
        },
        {
          key: 'securityDeposit',
          label: 'قيمة التأمين',
          type: 'number',
          validation: { min: 0 },
        },
        {
          key: 'paymentMethod',
          label: 'طريقة السداد',
          type: 'text',
          placeholder: 'شهري، أول كل شهر، تحويل بنكي...',
          validation: { maxLength: 1000 },
        },
      ],
    },

    {
      title: 'شروط العقد',
      icon: 'lucideFileText',
      fields: [
        {
          key: 'tenantObligations',
          label: 'التزامات المستأجر',
          type: 'dynamic-list',

          required: true,
          validation: { minItemLength: 10 },
        },
        {
          key: 'landlordObligations',
          label: 'التزامات المؤجر',
          type: 'dynamic-list',
          required: true,
          validation: { minItemLength: 10 },
        },
        {
          key: 'additionalTerms',
          label: 'شروط إضافية',
          type: 'textarea',
          validation: { maxLength: 2000 },
        },
      ],
    },

    {
      title: 'المرفقات',
      icon: 'lucidePaperclip',
      fields: [
        {
          key: 'attachments',
          label: 'المستندات المرفقة (بطاقات، وثائق ملكية)',
          type: 'file',
          placeholder: 'ارفع صور البطاقات أو مستندات الملكية المرفقة',
          validation: {
            maxFileSizeMB: 10,
            allowedExtensions: ['pdf', 'png', 'jpg', 'jpeg'],
          },
        },
      ],
    },

    {
      title: 'التوقيعات',
      icon: 'lucidePen',
      fields: [
        {
          key: 'landlordSignature',
          label: 'توقيع المؤجر',
          type: 'file',
          placeholder: 'صورة توقيع أو ختم المؤجر',
          validation: {
            maxFileSizeMB: 5,
            allowedExtensions: ['png', 'jpg', 'jpeg', 'pdf'],
          },
        },
        {
          key: 'tenantSignature',
          label: 'توقيع المستأجر',
          type: 'file',
          placeholder: 'صورة توقيع المستأجر',
          validation: {
            maxFileSizeMB: 5,
            allowedExtensions: ['png', 'jpg', 'jpeg', 'pdf'],
          },
        },
      ],
    },
  ],
};
