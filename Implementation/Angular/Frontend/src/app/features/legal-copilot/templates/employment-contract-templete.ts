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
          required: true
        },
        {
          key: 'companyRepresentative',
          label: 'اسم ممثل الشركة',
          type: 'text',
          required: true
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
          required: true
        },
        {
          key: 'nationalId',
          label: 'الرقم القومي',
          type: 'text',
          required: true
        },
        {
          key: 'employeeAddress',
          label: 'العنوان',
          type: 'textarea',
          required: true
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
          required: true
        },
        {
          key: 'department',
          label: 'القسم',
          type: 'text'
        },
        {
          key: 'workLocation',
          label: 'مكان العمل',
          type: 'text',
          required: true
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
          type: 'text',
          required: true
        },
        {
          key: 'allowances',
          label: 'البدلات',
          type: 'dynamic-list'
        },
        {
          key: 'benefits',
          label: 'المزايا',
          type: 'dynamic-list'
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
          required: true
        },
        {
          key: 'weeklyDays',
          label: 'أيام العمل',
          type: 'text',
          required: true
        },
        {
          key: 'probationPeriod',
          label: 'مدة التجربة',
          type: 'text'
        },
        {
          key: 'contractTerms',
          label: 'الشروط والأحكام',
          type: 'textarea',
          required: true
        }
      ]
    },

    {
      title: 'التوقيعات',
      icon: 'lucidePen',
      fields: [
        {
          key: 'employeeSignature',
          label: 'توقيع الموظف',
          type: 'file'
        },
        {
          key: 'employerSignature',
          label: 'توقيع صاحب العمل',
          type: 'file'
        }
      ]
    }
  ]
};
