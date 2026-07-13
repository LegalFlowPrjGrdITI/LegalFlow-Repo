import { DocumentTemplateSchema } from './../../models/template-field.model';
// objection-page.component.ts
import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowRight, lucideArrowLeft } from '@ng-icons/lucide';

import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';
import { OBJECTION_TEMPLATE_SCHEMA } from '../../templates/objection-template';

import { Button } from '../../../../shared/ui/button/button';
// import { DynamicFormRenderer } from '../dynamic-form-renderer/dynamic-form-render';
import {  Stepper } from '../../../../shared/ui/stepper/stepper';
// import { DocumentTemplateSchema } from '../../models/template-field.model';
// import { OBJECTION_TEMPLATE_SCHEMA } from './objection-template.schema';

@Component({
  selector: 'app-objection-page',
  standalone: true,
  imports: [DynamicFormRenderer, Stepper, Button, NgIcon],
  providers: [provideIcons({ lucideArrowRight, lucideArrowLeft })],
  templateUrl: './objection.html', // identical structure to lawsuit-page.html
  styleUrl: './objection.css',
})
export class ObjectionPage {
  
  schema: DocumentTemplateSchema | null = OBJECTION_TEMPLATE_SCHEMA;
  currentStep = 2;
  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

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
    console.log('Objection form data:', data, customFields);
    this.currentStep = 2;
    this.router.navigate(['/documents/objection/review']);
  }
}













// import { DocumentTemplateSchema } from '../../models/template-field.model';

// export const OBJECTION_TEMPLATE_SCHEMA: DocumentTemplateSchema = {
//   templateId: 'objection',
//   templateName: 'لائحة اعتراضية',
//   sections: [
//     {
//       title: 'معلومات الحكم',
//       icon: 'lucideGavel',
//       fields: [
//         { key: 'caseNumber', label: 'رقم القضية', type: 'text', required: true },
//         { key: 'judgmentNumber', label: 'رقم الحكم', type: 'text', required: true },
//         { key: 'judgmentDate', label: 'تاريخ الحكم', type: 'date', required: true },
//         { key: 'issuingCourt', label: 'المحكمة مصدرة الحكم', type: 'text', required: true },
//         { key: 'circuit', label: 'الدائرة / الدرجة', type: 'text' },
//         { key: 'judgmentType', label: 'نوع الحكم', type: 'text', placeholder: 'نهائي / ابتدائي' },
//       ],
//     },
//     {
//       title: 'أطراف القضية',
//       icon: 'lucideUsers',
//       fields: [
//         { key: 'appellantName', label: 'المعترض', type: 'text', required: true },
//         { key: 'respondentName', label: 'المعترض ضده', type: 'text', required: true },
//         { key: 'lawyerName', label: 'المحامي', type: 'text' },
//         { key: 'powerOfAttorneyNumber', label: 'رقم التوكيل (اختياري)', type: 'text' },
//       ],
//     },
//     {
//       title: 'موضوع الاعتراض',
//       icon: 'lucideTarget',
//       fields: [
//         {
//           key: 'objectionSubject',
//           label: 'موضوع الاعتراض',
//           type: 'textarea',
//           placeholder: 'اعتراض على الحكم الصادر بإلزام المدعى عليه بسداد مبلغ...',
//           required: true,
//         },
//       ],
//     },
//     {
//       title: 'الوقائع',
//       icon: 'lucideFileText',
//       fields: [
//         {
//           key: 'facts',
//           label: 'الوقائع',
//           type: 'textarea',
//           placeholder: 'الخلفية، الادعاءات، سير الإجراءات، الحكم الصادر...',
//           required: true,
//         },
//       ],
//     },
//     {
//       title: 'أسباب الاعتراض',
//       icon: 'lucideGavel',
//       fields: [
//         {
//           key: 'objectionGrounds',
//           label: 'سبب الاعتراض',
//           type: 'dynamic-group-list',
//           required: true,
//           groupFields: [
//             { key: 'title', label: 'عنوان السبب', type: 'text', placeholder: 'السبب الأول' },
//             { key: 'reason', label: 'سبب الاعتراض', type: 'text', placeholder: 'مخالفة الحكم للنظام' },
//             { key: 'explanation', label: 'الشرح', type: 'textarea', placeholder: 'شرح تفصيلي للسبب...' },
//             { key: 'supportingArticles', label: 'المواد النظامية الداعمة', type: 'text', placeholder: 'المادة 55' },
//             { key: 'relatedJudgments', label: 'الأحكام القضائية (اختياري)', type: 'text' },
//           ],
//         },
//       ],
//     },
//     {
//       title: 'النصوص القانونية',
//       icon: 'lucideList',
//       fields: [
//         {
//           key: 'legalArticles',
//           label: 'المادة القانونية',
//           type: 'dynamic-group-list',
//           groupFields: [
//             { key: 'law', label: 'القانون', type: 'text' },
//             { key: 'article', label: 'المادة', type: 'text' },
//             { key: 'explanation', label: 'الشرح', type: 'textarea' },
//           ],
//         },
//       ],
//     },
//     {
//       title: 'السوابق القضائية (اختياري)',
//       icon: 'lucideGavel',
//       fields: [
//         {
//           key: 'precedents',
//           label: 'السابقة القضائية',
//           type: 'dynamic-group-list',
//           groupFields: [
//             { key: 'court', label: 'المحكمة', type: 'text' },
//             { key: 'judgmentNumber', label: 'رقم الحكم', type: 'text' },
//             { key: 'date', label: 'التاريخ', type: 'text' },
//             { key: 'citation', label: 'سبب الاستشهاد', type: 'textarea' },
//           ],
//         },
//       ],
//     },
//     {
//       title: 'المرفقات',
//       icon: 'lucidePaperclip',
//       fields: [
//         { key: 'attachments', label: 'الحكم، العقود، الفواتير، الأدلة، الصور', type: 'file' },
//       ],
//     },
//     {
//       title: 'الطلبات',
//       icon: 'lucideTarget',
//       fields: [
//         {
//           key: 'requestedRelief',
//           label: 'الطلبات',
//           type: 'textarea',
//           placeholder: 'نلتمس من المحكمة:\n- قبول الاعتراض شكلاً.\n- نقض الحكم.\n- إعادة نظر الدعوى.',
//           required: true,
//         },
//       ],
//     },
//   ],
// };