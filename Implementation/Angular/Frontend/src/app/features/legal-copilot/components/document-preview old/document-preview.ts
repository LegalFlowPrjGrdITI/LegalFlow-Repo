// import { CommonModule } from '@angular/common';
// import { Component, inject, OnInit } from '@angular/core';
// import { Router } from '@angular/router';
// import { NgIcon, provideIcons } from '@ng-icons/core';
// import { lucideArrowLeft, lucideArrowRight } from '@ng-icons/lucide';
// import { Button } from '../../../../shared/ui/button/button';
// import { Stepper } from '../../../../shared/ui/stepper/stepper';
// import { DocumentPreviewModel } from '../../models/document-preview';
// import { DocumentTemplateSchema } from '../../models/template-field.model';
// import { RagService } from '../../services/rag-service';
// import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';
// interface AiSuggestion {
//   id: number;
//   title: string;
//   description: string;
// }

// @Component({
//   selector: 'app-document-preview',
//   standalone: true,
//   imports: [CommonModule, DynamicFormRenderer, Stepper, Button, NgIcon],
//   providers: [provideIcons({ lucideArrowRight, lucideArrowLeft })],

//   templateUrl: './document-preview.html',
//   styleUrls: ['./document-preview.css'],
// })
// export class DocumentPreview implements OnInit {
//   schema: DocumentTemplateSchema | undefined;

//   private readonly _ragService = inject(RagService);

//   readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

//   readonly currentStep = 3;

//   // Document Statistics

//   wordCount = 1247;
//   pageCount = 3;
//   attachmentsCount = 2;

//   preview?: DocumentPreviewModel;

//   constructor(private router: Router) {}
//   ngOnInit() {
//     const data = sessionStorage.getItem('document-preview');

//     console.log('Document Data : ', data);
//     if (data) {
//       this.preview = JSON.parse(data);
//     }
//   }

//   // AI Suggestions

//   suggestions: AiSuggestion[] = [
//     {
//       id: 1,
//       title: 'إضافة مادة قانونية',
//       description: 'اقتراح إضافة المادة ١٦٣ من القانون المدني لدعم الحيثيات القانونية.',
//     },
//     {
//       id: 2,
//       title: 'تعزيز الحجة',
//       description: 'يمكن تقوية الحجة بإضافة سوابق قضائية مشابهة.',
//     },
//     {
//       id: 3,
//       title: 'تحسين الصياغة',
//       description: 'تحسين بعض الفقرات لتصبح أكثر وضوحاً واحترافية.',
//     },
//     {
//       id: 4,
//       title: 'إضافة طلب',
//       description: 'اقتراح إضافة طلب احتياطي في نهاية المستند.',
//     },
//   ];

//   // Actions

//   editData(): void {
//     console.log('Edit Data');
//   }

//   exportDocument(): void {
//     console.log('Export Document');
//     this.router.navigate(['/legal-copilot/document-export']);
//   }

//   goBack(): void {
//     console.log('Back');
//     this.router.navigate(['/legal-copilot/memo-writer/employment-contract']);
//   }

//   applySuggestion(item: AiSuggestion): void {
//     console.log('Apply Suggestion:', item);
//   }
// }
