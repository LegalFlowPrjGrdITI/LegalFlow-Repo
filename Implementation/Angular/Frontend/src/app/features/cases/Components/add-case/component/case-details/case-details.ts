import { SelectOption } from './../../../../models/select-option';
import { RadioOption } from './../../../../models/radio-option';
import { CommonModule } from '@angular/common';
import { Component, Input,inject } from '@angular/core';
import { FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { UiCardComponent } from '../../../../shared/ui-card/ui-card';
import { UiInputComponent } from '../../../../shared/ui-input/ui-input';
import { UiTextareaComponent } from '../../../../shared/ui-textarea/ui-textarea';
import { UiSelectComponent } from '../../../../shared/ui-select/ui-select';
import { UiCheckboxComponent } from '../../../../shared/ui-checkbox/ui-checkbox';
import { UiDatePickerComponent } from '../../../../shared/ui-date-picker/ui-date-picker';
import { UiTipsCardComponent } from '../../../../shared/ui-tips-card/ui-tips-card';
import { UiCaseSummaryCardComponent } from '../../../../shared/ui-summary/ui-summary-card';
import { UiRadioGroupComponent } from '../../../../shared/ui-radio-group/ui-radio-group';

import { JwtService } from '../../../../../auth/services/Decode.service';
import { LawyerService } from '../../../../services/lawyer.service';
import { LawyersList } from '../../../../models/Lawyer/GetLawyerListResAndReq';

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
    UiCaseSummaryCardComponent,
    UiRadioGroupComponent,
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

  this.isSupervisor = this.jwtService.getIsSupervisor();

  this.supervisorLawyerId = this.jwtService.getSupervisorLawyerId();

  this.supervisorName = this.jwtService.getSupervisorName();

  this.loadLawyers();

  const initialIsSelf = !!this.caseDetailsForm.controls['currentLawyer'].value; 
  this.onCurrentLawyerToggle(initialIsSelf);

  this.caseDetailsForm.controls['currentLawyer'].valueChanges.subscribe((isSelf: boolean) => {
    this.onCurrentLawyerToggle(isSelf);
  });

  this.caseDetailsForm.controls['partyRole'].valueChanges.subscribe((role: string) => {
    this.applyClientNameToParty(role);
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

  isSupervisor = true;

  supervisorLawyerId: string | null = null;

  supervisorName: string | null = null;

  partyRoleOptions: RadioOption[] = [
    { value: 'plaintiff', label: 'المدعي' },
    { value: 'defendant', label: 'المدعى عليه' },
  ];
  
  
private loadLawyers(): void {

  this.isLoadingLawyers = true;
  this.lawyersError = null;

  this.lawyerService.GetLawyersList().subscribe({
    next: (res) => {
      this.isLoadingLawyers = false;
      this.lawyers = res.data
        .filter((lawyer: LawyersList) => lawyer.id !== this.currentUserId)
        .map((lawyer: LawyersList) => {
          const hint = lawyer.isSupervisor ? 'مدير المكتب' : '';
          return {
            value: lawyer.id,
            label: hint ? `${lawyer.name} (${hint})` : lawyer.name
          };
        });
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

  private applyClientNameToParty(role: string): void {
    const clientName = this.clientInformationForm.controls['fullName'].value?.trim() ?? '';
    if (!clientName) return;

    const plaintiffControl = this.caseDetailsForm.controls['plaintiff'];
    const defendantControl = this.caseDetailsForm.controls['defendant'];

    if (role === 'plaintiff') {
      plaintiffControl.setValue(clientName);
    } else if (role === 'defendant') {
      defendantControl.setValue(clientName);
    }
  }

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