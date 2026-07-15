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
          required: true
        },
        {
          key: 'landlordNationalId',
          label: 'الرقم القومي للمؤجر',
          type: 'text',
          required: true
        },
        {
          key: 'landlordAddress',
          label: 'عنوان المؤجر',
          type: 'textarea',
          required: true
        }
      ]
    },

    {
      title: 'بيانات المستأجر',
      icon: 'lucideUserRound',
      fields: [
        {
          key: 'tenantName',
          label: 'اسم المستأجر',
          type: 'text',
          required: true
        },
        {
          key: 'tenantNationalId',
          label: 'الرقم القومي للمستأجر',
          type: 'text',
          required: true
        },
        {
          key: 'tenantAddress',
          label: 'عنوان المستأجر',
          type: 'textarea',
          required: true
        }
      ]
    },

    {
      title: 'بيانات العقار',
      icon: 'lucideHouse',
      fields: [
        {
          key: 'propertyAddress',
          label: 'عنوان العقار',
          type: 'textarea',
          required: true
        },
        {
          key: 'propertyType',
          label: 'نوع العقار',
          type: 'text',
          required: true,
          placeholder: 'شقة، فيلا، محل، مكتب...'
        },
        {
          key: 'propertyDescription',
          label: 'وصف العقار',
          type: 'textarea'
        }
      ]
    },

    {
      title: 'مدة الإيجار',
      icon: 'lucideCalendar',
      fields: [
        {
          key: 'leaseStartDate',
          label: 'تاريخ بداية الإيجار',
          type: 'date',
          required: true
        },
        {
          key: 'leaseEndDate',
          label: 'تاريخ نهاية الإيجار',
          type: 'date',
          required: true
        }
      ]
    },

    {
      title: 'القيمة الإيجارية',
      icon: 'lucideWallet',
      fields: [
        {
          key: 'monthlyRent',
          label: 'قيمة الإيجار الشهري',
          type: 'number',
          required: true
        },
        {
          key: 'securityDeposit',
          label: 'قيمة التأمين',
          type: 'number'
        },
        {
          key: 'paymentMethod',
          label: 'طريقة السداد',
          type: 'text',
          placeholder: 'شهري، تحويل بنكي، نقداً...'
        }
      ]
    },

    {
      title: 'شروط العقد',
      icon: 'lucideFileText',
      fields: [
        {
          key: 'tenantObligations',
          label: 'التزامات المستأجر',
          type: 'dynamic-list',
          required: true
        },
        {
          key: 'landlordObligations',
          label: 'التزامات المؤجر',
          type: 'dynamic-list',
          required: true
        },
        {
          key: 'additionalTerms',
          label: 'شروط إضافية',
          type: 'textarea'
        }
      ]
    },

    {
      title: 'المرفقات',
      icon: 'lucidePaperclip',
      fields: [
        {
          key: 'attachments',
          label: 'المستندات المرفقة',
          type: 'file'
        }
      ]
    },

    {
      title: 'التوقيعات',
      icon: 'lucidePen',
      fields: [
        {
          key: 'landlordSignature',
          label: 'توقيع المؤجر',
          type: 'file'
        },
        {
          key: 'tenantSignature',
          label: 'توقيع المستأجر',
          type: 'file'
        }
      ]
    }
  ]
};
