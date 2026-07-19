import { CommonModule } from '@angular/common';
import { Component, inject, Input,OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';

import { UiCardComponent } from '../../../../shared/ui-card/ui-card';
import { UiInputComponent } from '../../../../shared/ui-input/ui-input';
import { UiTextareaComponent } from '../../../../shared/ui-textarea/ui-textarea';
import { UiSelectComponent } from '../../../../shared/ui-select/ui-select';
import { UiCheckboxComponent } from '../../../../shared/ui-checkbox/ui-checkbox';
import { UiDatePickerComponent } from '../../../../shared/ui-date-picker/ui-date-picker';
import { UiTipsCardComponent } from '../../../../shared/ui-tips-card/ui-tips-card';
// import { UiCaseSummaryCardComponent } from '../../shared/ui-case-summary-card/ui-case-summary-card';

import { SelectOption } from '../../../../models/select-option';
import { UiCaseSummaryCardComponent } from '../../../../shared/ui-summary/ui-summary-card';

// import { CaseService, Lawyer } from '../../../../../core/services/case.service'; // adjust path
import{LawyerService} from "../../../../../../core/services/lawyer.service";
import{LawyersList} from "../../../../../../core/models/Lawyer/GetLawyerListResAndReq";

// import { TokenService } from '../../../../../auth/services/token.service'; // adjust path to match your project
import{TokenService} from "../../../../../../core/services/tokens/token.service";
import { CaseService } from '../../../../../../core/services/case.service';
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
    
  ],
  templateUrl: './case-details.html',
  styleUrl: './case-details.css'
})
export class CaseDetailsComponent implements OnInit {


 private lawyerService = inject(LawyerService);
private tokenService = inject(TokenService);


ngOnInit(): void {

  this.currentUserId = this.tokenService.getCurrentUser()?.id ?? null;

  this.loadLawyers();

  this.caseDetailsForm.controls['currentLawyer'].valueChanges.subscribe((isSelf: boolean) => {
    this.onCurrentLawyerToggle(isSelf);
  });
}

  // ============================
  // Forms
  // ============================

  @Input({ required: true })
  caseDetailsForm!: FormGroup;

  @Input({ required: true })
  basicInformationForm!: FormGroup;

  @Input({ required: true })
  clientInformationForm!: FormGroup;

  // ============================
  // Select Lists
  // ============================

  lawyers: SelectOption[] = [];
isLoadingLawyers = false;
lawyersError: string | null = null;

currentUserId: string | null = null;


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
    },
    error: (err) => {
      this.isLoadingLawyers = false;
      this.lawyersError = 'حدث خطأ أثناء تحميل قائمة المحامين';
      console.error(err);
    }
  });
}

private onCurrentLawyerToggle(isSelf: boolean): void {

  const responsibleLawyerControl = this.caseDetailsForm.controls['responsibleLawyer'];

  if (isSelf && this.currentUserId) {
    responsibleLawyerControl.setValue(this.currentUserId);
    responsibleLawyerControl.disable();
  } else {
    responsibleLawyerControl.enable();
    responsibleLawyerControl.setValue('');
  }
}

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
  //     label: 'سارة إبراهيم'
  //   }

  // ];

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

  priorities: SelectOption[] = [

    {
      value: 'High',
      label: 'عالية'
    },

    {
      value: 'Medium',
      label: 'متوسطة'
    },

    {
      value: 'Low',
      label: 'منخفضة'
    }

  ];

  // ============================
  // Tips
  // ============================

  tips: string[] = [

    'راجع جميع بيانات القضية قبل الحفظ.',

    'حدد المحكمة المختصة بدقة.',

    'أضف الطلبات القانونية بصورة واضحة.',

    'قم بإسناد القضية إلى المحامي المسؤول.',

    'يمكن إضافة ملاحظات داخلية لا تظهر للعميل.'

  ];

}