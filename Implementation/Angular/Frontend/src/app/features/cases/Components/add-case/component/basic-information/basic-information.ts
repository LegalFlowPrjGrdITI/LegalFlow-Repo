import { SelectOption } from './../../../../models/select-option';
import { RadioOption } from './../../../../models/radio-option';
import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';

import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideFileText,
  lucideHash,
  lucideTag,
  lucideActivity,
  lucideAlertTriangle,
  lucideCalendar,
  lucideLightbulb,
  lucideFileCode
} from '@ng-icons/lucide';

import { UiCardComponent } from '../../../../shared/ui-card/ui-card';
import { UiInputComponent } from '../../../../shared/ui-input/ui-input';
import { UiTextareaComponent } from '../../../../shared/ui-textarea/ui-textarea';
import { UiSelectComponent } from '../../../../shared/ui-select/ui-select';
import { UiDatePickerComponent } from '../../../../shared/ui-date-picker/ui-date-picker';
import { UiTipsCardComponent } from '../../../../shared/ui-tips-card/ui-tips-card';
import { UiRadioGroupComponent } from '../../../../shared/ui-radio-group/ui-radio-group';

@Component({
  selector: 'app-basic-information',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NgIcon,
    UiCardComponent,
    UiInputComponent,
    UiSelectComponent,
    UiRadioGroupComponent,
    UiDatePickerComponent,
    UiTextareaComponent,
    UiTipsCardComponent
  ],
  providers: [
    provideIcons({
      lucideFileText,
      lucideHash,
      lucideTag,
      lucideActivity,
      lucideAlertTriangle,
      lucideCalendar,
      lucideLightbulb,
      lucideFileCode
    })
  ],
  templateUrl: './basic-information.html',
  styleUrl: './basic-information.css'
})
export class BasicInformationComponent {

  @Input({ required: true }) form!: FormGroup;

  caseTypes: SelectOption[] = [
    { value: 'عقاري', label: 'عقاري' },
    { value: 'تجاري', label: 'تجاري' },
    { value: 'جنائي', label: 'جنائي' },
    { value: 'أحوال شخصية', label: 'أحوال شخصية' }
  ];

  statusList: SelectOption[] = [
    { value: 0, label: 'مسودة' },
    { value: 1, label: 'نشطة' },
    { value: 2, label: 'مفتوحة' },
    { value: 3, label: 'قيد التنفيذ' },
    { value: 4, label: 'مغلقة' },
    { value: 5, label: 'مؤرشفة' },
    { value: 6, label: 'مؤجلة' }
  ];

  riskLevels: RadioOption[] = [
    { value: 'منخفض', label: 'منخفض' },
    { value: 'متوسط', label: 'متوسط' },
    { value: 'عالي', label: 'عالي' }
  ];

  caseTips: string[] = [
    'اختر عنوانًا واضحًا ومختصرًا للقضية.',
    'حدد نوع القضية بدقة لضمان تطبيق الإجراءات الصحيحة.',
    'استخدم درجة الأولوية لترتيب القضايا حسب الأهمية.'
  ];
}

export type BasicInformationForm = FormGroup<{
  number: FormControl<string>;
  title: FormControl<string>;
  type: FormControl<string>;
  status: FormControl<number | null>;
  riskLevel: FormControl<string>;
  startDate: FormControl<string>;
  endDate: FormControl<string>;
  court: FormControl<string>;
  archiveNumber: FormControl<string>;
  description: FormControl<string>;
  notes: FormControl<string>;
}>;