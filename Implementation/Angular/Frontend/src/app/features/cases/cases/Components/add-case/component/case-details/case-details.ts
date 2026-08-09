import { JwtService } from './../../../../../../auth/services/Decode.service';
import { LawyersList } from './../../../../../../../core/models/Lawyer/GetLawyerListResAndReq';
import { LawyerService } from './../../../../../../../core/services/lawyer.service';
import { CommonModule } from '@angular/common';
import { Component, Input,inject, signal } from '@angular/core';
import { FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { UiCardComponent } from '../../../../shared/ui-card/ui-card';
import { UiInputComponent } from '../../../../shared/ui-input/ui-input';
import { UiTextareaComponent } from '../../../../shared/ui-textarea/ui-textarea';
import { UiSelectComponent } from '../../../../shared/ui-select/ui-select';
import { UiCheckboxComponent } from '../../../../shared/ui-checkbox/ui-checkbox';
import { UiDatePickerComponent } from '../../../../shared/ui-date-picker/ui-date-picker';
import { UiTipsCardComponent } from '../../../../shared/ui-tips-card/ui-tips-card';
import { UiCaseSummaryCardComponent } from '../../../../shared/ui-summary/ui-summary-card';

import { SelectOption } from '../../../../models/select-option';

@Component({
  selector: 'app-case-details',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,

    UiCardComponent,
    UiInputComponent,
    UiTextareaComponent,
    UiSelectComponent,
    UiCheckboxComponent,
    UiDatePickerComponent,
    UiTipsCardComponent,
    UiCaseSummaryCardComponent
  ],
  templateUrl: './case-details.html',
  styleUrl: './case-details.css'
})
export class CaseDetailsComponent {

  //==================================================
  // Forms
  //==================================================

  @Input({ required: true })
  caseDetailsForm!: FormGroup;

  @Input({ required: true })
  basicInformationForm!: FormGroup;

  @Input({ required: true })
  clientInformationForm!: FormGroup;




   private lawyerService = inject(LawyerService);
private jwtService = inject(JwtService);


ngOnInit(): void {

  this.currentUserId = this.jwtService.getUserId();

  this.loadLawyers();

  const initialIsSelf = !!this.caseDetailsForm.controls['currentLawyer'].value; 
  this.onCurrentLawyerToggle(initialIsSelf);

  this.caseDetailsForm.controls['currentLawyer'].valueChanges.subscribe((isSelf: boolean) => {
    this.onCurrentLawyerToggle(isSelf);
  });

  
}


  //==================================================
  // Dropdown Lists
  //==================================================

  courts: SelectOption[] = [

    {
      value: 'civil',
      label: 'المحكمة المدنية'
    },

    {
      value: 'criminal',
      label: 'المحكمة الجنائية'
    },

    {
      value: 'commercial',
      label: 'المحكمة التجارية'
    }

  ];

  // lawyers: SelectOption[] = [

  //   {
  //     value: 1,
  //     label: 'أحمد محمد'
  //   },

  //   {
  //     value: 2,
  //     label: 'محمد علي'
  //   },

  //   {
  //     value: 3,
  //     label: 'عبدالله حسن'
  //   }

  // ];

   lawyers: SelectOption[] = [];

   
  isLoadingLawyers = false;
  lawyersError: string | null = null;
  
  currentUserId: string | null = null;
  
law=signal<SelectOption[]>([])  
private loadLawyers(): void {

  this.isLoadingLawyers = true;
  this.lawyersError = null;

  this.lawyerService.GetLawyersList().subscribe({
    next: (res) => {
      this.isLoadingLawyers = false;
      this.lawyers = res.data.map((lawyer: LawyersList) => ({
        value: lawyer.id,
        label: lawyer.name
      }));
      

  //     this.lawyers = res.data
  
  // .map((lawyer: LawyersList) => ({
  //   value: "islam",
  //   label: "islam"
  // }))
  // .filter((lawyer) => 
  //   !lawyer.label.includes('alimohamedelnaggar204@gmail.com')
  // );

  // this.law.set(this.lawyers)

      console.log('Loaded lawyers:', this.lawyers);
    },
    error: (err) => {
      this.isLoadingLawyers = false;
      // this.lawyer=res.data.map((lawyer:lawyersList)=>{})
        
      this.lawyersError = 'حدث خطأ أثناء تحميل قائمة المحامين';
      console.error(err);
    }
  });
}
  
  // private onCurrentLawyerToggle(isSelf: boolean): void {
  
  //   const responsibleLawyerControl = this.caseDetailsForm.controls['responsibleLawyer'];
  
  //   if (isSelf && this.currentUserId) {
  //     responsibleLawyerControl.setValue(this.currentUserId);
  //     responsibleLawyerControl.disable();
  //     console.log('Current user ID set as responsible lawyer:', this.currentUserId);
  //   } else {
  //     responsibleLawyerControl.enable();
  //     responsibleLawyerControl.setValue('');
  //   }
  // }


  //==================================================
  // Summary Card
  //==================================================
private onCurrentLawyerToggle(isSelf: boolean): void {

  const responsibleLawyerControl = this.caseDetailsForm.controls['responsibleLawyer'];

  if (isSelf) {
    if (this.currentUserId) {
      responsibleLawyerControl.setValue(this.currentUserId);
      // ✅ Clear validators instead of disabling the control
      responsibleLawyerControl.clearValidators();
      console.log('Current user ID set as responsible lawyer:', this.currentUserId);
    }
  } else {
    // ✅ Re-enable required validation for dropdown selection
    responsibleLawyerControl.setValidators([Validators.required]);

    if (responsibleLawyerControl.value === this.currentUserId) {
      responsibleLawyerControl.setValue('');
    }
  }
  console.log('Current user ID:', this.currentUserId);
  console.log('Responsible lawyer control value:', responsibleLawyerControl.value);
  // ✅ Force Angular to recalculate validity immediately
  responsibleLawyerControl.updateValueAndValidity();
}

  currentStep = 'تفاصيل القضية';

  //==================================================
  // Tips
  //==================================================

  tips: string[] = [

    'تأكد من كتابة أسماء الأطراف كاملة.',

    'اكتب موضوع الدعوى بشكل واضح ومختصر.',

    'قم بإدخال الوقائع بالتسلسل الزمني.',

    'حدد المحكمة المختصة قبل الحفظ.',

    'اختر المحامي المسؤول عن متابعة القضية.'

  ];

}