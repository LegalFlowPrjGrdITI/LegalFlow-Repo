import { DocumentTemplateSchema } from '../models/template-field.model';

export const EMPLOYMENT_CONTRACT_TEMPLATE: DocumentTemplateSchema = {
  templateId: 'employment-contract',
  templateName: 'عقد عمل',
  sections: [
    {
      title: 'بيانات صاحب العمل',
      icon: 'lucideBuilding2',
      fields: [
        {
          key: 'companyName',
          label: 'اسم الشركة',
          type: 'text',
          required: true
        },
        {
          key: 'companyAddress',
          label: 'عنوان الشركة',
          type: 'textarea',
          required: true,
          validation: { minLength: 3, maxLength: 150 }
        },
        {
          key: 'companyRepresentative',
          label: 'اسم ممثل الشركة',
          type: 'text',
          required: true,
          validation: { minLength: 3, maxLength: 100 }
        },
        {
          key: 'companyAddress',
          label: 'عنوان الشركة',
          type: 'textarea',
          required: true,
          validation: { minLength: 10, maxLength: 300 }
        }
      ]
    },

    {
      title: 'بيانات الموظف',
      icon: 'lucideUser',
      fields: [
        {
          key: 'employeeName',
          label: 'اسم الموظف',
          type: 'text',
          required: true,
          validation: { minLength: 10, maxLength: 150 }
        },
        {
          key: 'nationalId',
          label: 'الرقم القومي',
          type: 'number',
          required: true,
          placeholder: 'أدخل 14 رقم باللغة الإنجليزية',
          validation: {
            pattern: '^[0-9]{14}$',
            patternErrorMessage: 'الرقم القومي يجب أن يتكون من 14 رقمًا فقط'
          }
        },
        {
          key: 'employeeAddress',
          label: 'العنوان',
          type: 'textarea',
          required: true,
          validation: { minLength: 10, maxLength: 300 }
        }
      ]
    },

    {
      title: 'بيانات الوظيفة',
      icon: 'lucideBriefcase',
      fields: [
        {
          key: 'jobTitle',
          label: 'المسمى الوظيفي',
          type: 'text',

          required: true,
          validation: { minLength: 2, maxLength: 100 }
        },
        {
          key: 'department',
          label: 'القسم',
          type: 'text',
          validation: { maxLength: 100 }
        },
        {
          key: 'workLocation',
          label: 'مكان العمل',
          type: 'text',
          required: true,
          validation: { minLength: 3, maxLength: 150 }
        }
      ]
    },

    {
      title: 'مدة العقد',
      icon: 'lucideCalendar',
      fields: [
        {
          key: 'contractStartDate',
          label: 'تاريخ بداية العقد',
          type: 'date',
          required: true
        },
        {
          key: 'contractEndDate',
          label: 'تاريخ نهاية العقد',
          type: 'date'
        }
      ]
    },

    {
      title: 'الراتب والمزايا',
      icon: 'lucideWallet',
      fields: [
        {
          key: 'basicSalary',
          label: 'الراتب الأساسي',

          type: 'number',
          required: true,
          validation:{
            min:0
          },
          placeholder: 'مثال: 5000 جنيه مصري'
        },
        {
          key: 'allowances',
          label: 'البدلات',
          type: 'dynamic-list',
          validation: { minItemLength: 3 }
        },
        {
          key: 'benefits',
          label: 'المزايا',
          type: 'dynamic-list',
          validation: { minItemLength: 3 }
        }
      ]
    },

    {
      title: 'شروط العقد',
      icon: 'lucideFileText',
      fields: [
        {
          key: 'workingHours',
          label: 'ساعات العمل',
          type: 'text',

          required: true,
          placeholder: 'مثال: 8 ساعات يومياً'
        },
        {
          key: 'weeklyDays',
          label: 'أيام العمل',
          type: 'text',

          required: true,
          placeholder: 'مثال: 5 أيام في الأسبوع'
        },
        {
          key: 'probationPeriod',
          label: 'مدة التجربة',

          type: 'text',
          placeholder: 'مثال: ثلاثة أشهر'
        },
        {
          key: 'contractTerms',
          label: 'الشروط والأحكام',
          type: 'textarea',

          required: true,
          validation: { minLength: 20, maxLength: 3000 }
        }
      ]
    },

    {
      title: 'التوقيعات',
      icon: 'lucidePen',
      fields: [
        {
          key: 'employeeSignature',

          label: 'توقيع الموظف (صورة التوقيع)',
          type: 'file',
          placeholder: 'ارفع صورة واضحة للتوقيع الإلكتروني أو المسح الضوئي',
          validation: {
            maxFileSizeMB: 5,
            allowedExtensions: ['png', 'jpg', 'jpeg', 'pdf']
          }
        },
        {
          key: 'employerSignature',
          label: 'توقيع صاحب العمل (صورة التوقيع)',
          type: 'file',
          placeholder: 'ارفع صورة واضحة للتوقيع أو ختم الشركة',
          validation: {
            maxFileSizeMB: 5,
            allowedExtensions: ['png', 'jpg', 'jpeg', 'pdf']
          }
        }
      ]
    }
  ]
};
