// import { CommonModule } from '@angular/common';
// import { Component, OnInit, ViewChild } from '@angular/core';
// import { ActivatedRoute, Router } from '@angular/router';
// import { NgIcon, provideIcons } from '@ng-icons/core';
// import { lucideArrowLeft, lucideArrowRight, lucideInfo } from '@ng-icons/lucide';

// import { DynamicFormRendererComponent } from '../../../shared/ui/dynamic-form-renderer/dynamic-form-renderer.component';
// import { ButtonComponent } from '../../../shared/ui/button/button.component';
// import { StepperComponent } from '../../../shared/ui/stepper/stepper.component';
// import { TipsCardComponent } from '../../../shared/ui/tips-card/tips-card.component';

// import { CASE_SCHEMAS } from '../case-schemas';

// @Component({
//   selector: 'app-new-case-wizard',
//   standalone: true,
//   imports: [
//     CommonModule,
//     DynamicFormRendererComponent,
//     StepperComponent,
//     ButtonComponent,
//     NgIcon,
//     TipsCardComponent
//   ],
//   providers: [provideIcons({ lucideArrowLeft, lucideArrowRight, lucideInfo })],
//   templateUrl: './new-case-wizard.component.html',
//   styleUrl: './new-case-wizard.component.css'
// })
// export class NewCaseWizardComponent implements OnInit {

//   @ViewChild('renderer') renderer!: DynamicFormRendererComponent;

//   currentStep = 1;
//   isLoading = false;

//   readonly wizardSteps = [
//     'المعلومات الأساسية',
//     'بيانات العميل',
//     'تفاصيل القضية',
//     'المستندات والمستنتجات'
//   ];

//   schema: any;
//   sidebarTips: string[] = [];

//   constructor(private route: ActivatedRoute, private router: Router) {}

//   ngOnInit() {
//     // For now we start at step 1. You can use route param later.
//     this.loadStep(1);
//   }

//   loadStep(step: number) {
//     this.currentStep = step;
    
//     switch (step) {
//       case 1:
//         this.schema = CASE_SCHEMAS.step1;
//         this.sidebarTips = [
//           'تأكد من إدخال رقم القضية بشكل صحيح',
//           'اختر نوع القضية بدقة لتحسين التصنيف',
//           'صف القضية باختصار ووضوح'
//         ];
//         break;
//       case 2:
//         this.schema = CASE_SCHEMAS.step2;
//         this.sidebarTips = [
//           'أدخل بيانات العميل كاملة',
//           'رقم الهاتف مهم للتواصل',
//           'يمكنك إضافة حقول مخصصة في الأسفل'
//         ];
//         break;
//       case 3:
//         this.schema = CASE_SCHEMAS.step3;
//         this.sidebarTips = ['أدخل بيانات الخصم بدقة', 'حدد تاريخ الواقعة إن وجد'];
//         break;
//       case 4:
//         this.schema = CASE_SCHEMAS.step4;
//         this.sidebarTips = ['ارفق المستندات المهمة', 'حدد موعد الجلسة الأولى'];
//         break;
//     }
//   }

//   onNext() {
//     if (!this.renderer.validateAndFocus()) return;

//     if (this.currentStep < 4) {
//       this.loadStep(this.currentStep + 1);
//     } else {
//       this.saveAndGoToPreview();
//     }
//   }

//   onPrevious() {
//     if (this.currentStep > 1) {
//       this.loadStep(this.currentStep - 1);
//     }
//   }

//   private saveAndGoToPreview() {
//     this.isLoading = true;
//     const formData = this.renderer.getFormValue();

//     // Save to sessionStorage (or call API)
//     sessionStorage.setItem('new-case-data', JSON.stringify(formData));

//     this.router.navigate(['/cases/preview']);
//     this.isLoading = false;
//   }
// }