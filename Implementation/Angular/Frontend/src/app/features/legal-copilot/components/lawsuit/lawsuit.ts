// import { Component } from '@angular/core';
// // import { DynamicFormRenderer } from '../dynamic-form-renderer/dynamic-form-render';
// // import { LAWSUIT_TEMPLATE_SCHEMA } from './lawsuit-template.schema';

// @Component({
//   selector: 'app-lawsuit-page',
//   standalone: true,
//   imports: [DynamicFormRenderer],
//   template: `
//     <app-dynamic-form-renderer [schema]="schema"></app-dynamic-form-renderer>
//     <button (click)="onSubmit()">إنشاء المذكرة</button>
//   `,
// })
// export class LawsuitPage {
//   schema = LAWSUIT_TEMPLATE_SCHEMA;

//   onSubmit(): void {
//     // grab the value from the renderer via ViewChild, e.g.:
//     // const { data, customFields } = this.renderer.getFormValue();
//     // send `data` to your PDF/Word generation endpoint
//   }
// }


import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowRight, lucideArrowLeft } from '@ng-icons/lucide';

import { Button } from '../../../../shared/ui/button/button';
// import { DynamicFormRenderer } from '../dynamic-form-renderer/dynamic-form-render';
// import { StepperComponent, StepperStep } from '../../../../shared/ui/stepper/stepper';
// import { DocumentTemplateSchema } from '../../models/template-field.model';
// import { LAWSUIT_TEMPLATE_SCHEMA } from './lawsuit-template.schema';

@Component({
  selector: 'app-lawsuit-page',
  standalone: true,
  imports: [DynamicFormRenderer, Button, NgIcon,Stepper],
  providers: [provideIcons({ lucideArrowRight, lucideArrowLeft })],
  templateUrl: './lawsuit.html',
  styleUrl: './lawsuit.css',
})
export class LawsuitPage {
  schema: DocumentTemplateSchema | null = LAWSUIT_TEMPLATE_SCHEMA;

  currentStep = 1;
  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];
  // readonly currentStep = 2;
  // wizardSteps: Stepper[] = [
  //   { label: 'بيانات المستند' },
  //   { label: 'المراجعة والمعاينة' },
  //   { label: 'التصدير' },
  // ];

  constructor(private router: Router) {}

  goBack(): void {
    this.router.navigate(['/documents']);
  }

  onSubmit(renderer: DynamicFormRenderer): void {
    if (!renderer.form.valid) {
      renderer.form.markAllAsTouched();
      return;
    }

    const { data, customFields } = renderer.getFormValue();

    console.log('Lawsuit form data:', data, customFields);
    // TODO: pass this to a draft/state service so the next step (review) can read it

    this.currentStep = 2;
    this.router.navigate(['/documents/lawsuit/review']);
  }
}


// lawsuit-template.schema.ts
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { LAWSUIT_TEMPLATE_SCHEMA } from '../../templates/law-suit-template';
// lawsuit-template.schema.ts
// import { DocumentTemplateSchema } from '../../models/template-field.model';
// lawsuit-template.schema.ts
// import { DocumentTemplateSchema } from '../../models/template-field.model';

// export const LAWSUIT_TEMPLATE_SCHEMA: DocumentTemplateSchema = {
//   templateId: 'lawsuit',
//   templateName: 'دعوى قضائية',
//   sections: [
//     {
//       title: 'معلومات القضية',
//       icon: 'lucideBriefcase',
//       fields: [
//         { key: 'caseNumber', label: 'رقم القضية', type: 'text', placeholder: 'مثال: 1447/12345', required: true },
//         { key: 'courtName', label: 'اسم المحكمة', type: 'text', placeholder: 'المحكمة العامة بـ...', required: true },
//         { key: 'sessionDate', label: 'تاريخ الجلسة', type: 'date' },
//         { key: 'caseType', label: 'نوع القضية', type: 'text', placeholder: 'مدنية / تجارية / عمالية...' },
//         { key: 'circuit', label: 'الدائرة', type: 'text', placeholder: 'الدائرة التجارية الأولى' },
//       ],
//     },
//     {
//       title: 'أطراف القضية',
//       icon: 'lucideUsers',
//       fields: [
//         { key: 'plaintiffName', label: 'اسم المدعي', type: 'text', required: true },
//         { key: 'defendantName', label: 'اسم المدعى عليه', type: 'text', required: true },
//         { key: 'lawyerName', label: 'المحامي الممثل', type: 'text' },
//       ],
//     },
//     {
//       title: 'موضوع الدعوى',
//       icon: 'lucideTarget',
//       fields: [
//         { key: 'subject', label: 'موضوع الدعوى', type: 'textarea', placeholder: 'مطالبة مالية ناشئة عن عقد توريد...', required: true },
//       ],
//     },
//     {
//       title: 'وقائع الدعوى',
//       icon: 'lucideFileText',
//       fields: [
//         { key: 'facts', label: 'الوقائع', type: 'textarea', placeholder: 'اكتب الوقائع بالتسلسل الزمني...', required: true },
//       ],
//     },
//     {
//       title: 'الأسانيد النظامية',
//       icon: 'lucideGavel',
//       fields: [
//         { key: 'legalGrounds', label: 'الأسانيد النظامية', type: 'dynamic-list' },
//       ],
//     },
//     {
//       title: 'النصوص القانونية',
//       icon: 'lucideList',
//       fields: [
//         { key: 'legalArticles', label: 'المواد القانونية المستند إليها', type: 'dynamic-list' },
//       ],
//     },
//     {
//       title: 'السوابق القضائية',
//       icon: 'lucideGavel',
//       fields: [
//         { key: 'precedents', label: 'الأحكام والسوابق القضائية', type: 'dynamic-list' },
//       ],
//     },
//     {
//       title: 'الطلبات',
//       icon: 'lucideTarget',
//       fields: [
//         { key: 'requests', label: 'الطلبات', type: 'textarea', placeholder: '- إلزام المدعى عليه بسداد المبلغ...', required: true },
//       ],
//     },
//     {
//       title: 'المرفقات',
//       icon: 'lucidePaperclip',
//       fields: [
//         { key: 'attachments', label: 'مستندات وأدلة الدعوى', type: 'file' },
//       ],
//     },
//   ],
// };