import { ClientService } from './../../../../services/client.service';
import { ClientResponseData } from './../../../../models/Client/AddClientReqAndResp';
import { CommonModule } from '@angular/common';

import { UiCardComponent } from '../../../../shared/ui-card/ui-card';
import { UiInputComponent } from '../../../../shared/ui-input/ui-input';
import { UiSelectComponent } from '../../../../shared/ui-select/ui-select';
import { UiDatePickerComponent } from '../../../../shared/ui-date-picker/ui-date-picker';
import { UiRadioGroupComponent } from '../../../../shared/ui-radio-group/ui-radio-group';
import { UiTextareaComponent } from '../../../../shared/ui-textarea/ui-textarea';
import { UiCheckboxComponent } from '../../../../shared/ui-checkbox/ui-checkbox';
import { UiTipsCardComponent } from '../../../../shared/ui-tips-card/ui-tips-card';

import { SelectOption } from '../../../../models/select-option';
import { RadioOption } from '../../../../models/radio-option';


// AFTER
import { Component, EventEmitter, inject, Input, OnInit, Output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-execution-document',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    UiCardComponent,
    UiInputComponent,
    UiSelectComponent,
    UiDatePickerComponent,
    UiRadioGroupComponent,
    UiTextareaComponent,
    UiCheckboxComponent,
    UiTipsCardComponent
  ],
  templateUrl: './execution-document.html',
  styleUrl: './execution-document.css'
})
export class ClientInformationComponent implements OnInit {

  // ADD
 
  detailFields = [
    'fullName',
    'nationalId',
    'phoneNumber',
    'email',
    'address',
    'governorate',
    'birthDate',
    'gender',
    'jobTitle',
    'employer',
    'maritalStatus',
    'notes',
    'sendWelcomeEmail'
  ];

  ngOnInit(): void {
    this.form.controls['clientStatus'].valueChanges.subscribe(() => {
      this.resetDetailState();
      this.applyMode();
    });

    this.form.controls['partyRole'].valueChanges.subscribe((role: string) => {
      this.partyRoleChanged.emit(role);
    });

    this.applyMode();
  }

  private applyMode(): void {
    const isExisting = this.form.controls['clientStatus'].value === 'existing';
    this.setDetailFieldsDisabled(isExisting);
  }

  private setDetailFieldsDisabled(disabled: boolean): void {
    this.detailFields.forEach((key) => {
      const control = this.form.controls[key];
      if (disabled) {
        control.disable();
      } else {
        control.enable();
      }
    });
  }

  private resetDetailState(): void {
    this.selectedClient.set(null);
    this.searchControl.reset();
    this.searchResults.set([]);
    this.clientSelected.emit(null);
    this.clientSelectObject.emit(null);

    this.form.patchValue({
      fullName: '',
      nationalId: '',
      phoneNumber: '',
      email: '',
      address: '',
      governorate: '',
      birthDate: '',
      gender: '',
      jobTitle: '',
      employer: '',
      maritalStatus: '',
      notes: '',
      partyRole: '',
      sendWelcomeEmail: true
    });
  }


  @Input({ required: true })
  form!: FormGroup;

  @Input()
  isEditMode = false;


  // ADD
private clientService = inject(ClientService);

  @Output()
clientSelected = new EventEmitter<string | null>();

@Output()
clientSelectObject = new EventEmitter<ClientResponseData | null>();

@Output()
partyRoleChanged = new EventEmitter<string>();

searchControl = new FormControl('', [Validators.pattern(/^\d{14}$/)]);

searchResults = signal<ClientResponseData[]>([]);
isSearching = signal(false);
searchError = signal<string | null>(null);
selectedClient = signal<ClientResponseData | null>(null);





  clientStatusOptions: RadioOption[] = [
    { value: 'new', label: 'عميل جديد' },
    { value: 'existing', label: 'عميل موجود' },
    // { value: 'both', label: 'عميل جديد وعميل موجود' }
  ];

  genderOptions: RadioOption[] = [
    { value: 'ذكر', label: 'ذكر' },
    { value: 'أنثى', label: 'أنثى' }
  ];

  partyRoleOptions: RadioOption[] = [
    { value: 'plaintiff', label: 'المدعي' },
    { value: 'defendant', label: 'المدعى عليه' },
  ];

  governorates: SelectOption[] = [
    { value: 'القاهرة', label: 'القاهرة' },
    { value: 'الجيزة', label: 'الجيزة' },
    { value: 'الإسكندرية', label: 'الإسكندرية' }
  ];

  maritalStatuses: SelectOption[] = [
    { value: 'أعزب', label: 'أعزب' },
    { value: 'متزوج', label: 'متزوج' },
    {value:"مطلق",label:"مطلق"},
    {value:"أرمل",label:"أرمل"}

  ];

  clientTips = [
    'تأكد من صحة بيانات العميل قبل الحفظ.',
    'راجع المستندات الشخصية الخاصة بالعميل.',
    'أدخل جميع البيانات لتسهيل متابعة العميل.'
  ];




  // ADD
searchClients(): void {

  if (this.searchControl.invalid) {
    this.searchControl.markAsTouched();
    return;
  }

  const term = this.searchControl.value?.trim();

  if (!term) {
    this.searchResults.set([]);
    return;
  }

  this.isSearching.set(true);
  this.searchError.set(null);

  this.clientService.SearchClient(term).subscribe({
    next: (res) => {
      this.isSearching.set(false);
      this.searchResults.set(res.data);
    },
    error: (err) => {
      this.isSearching.set(false);
      this.searchError.set('حدث خطأ أثناء البحث عن العميل');
      console.error(err);
    }
  });
}

selectClient(client: ClientResponseData): void {
  this.selectedClient.set(client);
  this.clientSelected.emit(client.id);
  this.clientSelectObject.emit(client);

  this.form.patchValue({
    fullName: client.name,
    nationalId: client.nationalId,
    phoneNumber: client.phoneNumber,
    email: client.email,
    address: client.address,
    governorate: client.city,       // TODO: confirm city -> governorate mapping
    birthDate: client.dateOfBirth,
    gender: client.gender,
    jobTitle: client.occupation,
    employer: client.employer,
    maritalStatus: client.maritalStatus,
    notes: client.notes
  });

  this.applyMode();

}

clearSelectedClient(): void {
  this.resetDetailState();
  this.applyMode();
}

}