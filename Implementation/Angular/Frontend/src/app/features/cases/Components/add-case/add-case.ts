import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CourtDto, CourtService } from './../../../../core/services/court.service';
import {
    SessionDto,
    SessionService,
    SessionStatus,
    SessionType,
} from './../../../../core/services/session.service';
import { DocumentsComponent } from './../../cases/Components/add-case/component/document-case/documents-case';
import { ClientInformationComponent } from './../../cases/Components/add-case/component/execution-document/execution-document';
import { WizardStep } from './../../cases/models/wizard-step.';

import { UiStepperComponent } from '../../shared/ui-stepper/ui-stepper';
import { BasicInformationComponent } from './component/basic-information/basic-information';
import { CaseDetailsComponent } from './component/case-details/case-details';
import { UiWizardFooterComponent } from './component/ui-wizard-footer/ui-wizard-footer';
// ADD
import { ActivatedRoute, Router } from '@angular/router';
import { firstValueFrom, forkJoin } from 'rxjs';
import { ClientResponseData } from '../../../../core/models/Client/AddClientReqAndResp';
import { AddDocumentRequestWithConfidential } from '../../../../core/models/Document/AddDocumentResAndReq';
import { LawyersList } from '../../../../core/models/Lawyer/GetLawyerListResAndReq';
import {
    AssignedClientResponse,
    AssignedLawyerResponse,
    CaseClaimSummary,
    CasePartyDto,
    CaseService,
} from '../../../../core/services/case.service'; // adjust path
import { ClaimService } from '../../../../core/services/claim.service';
import { ClientService } from '../../../../core/services/client.service';
import {
    CaseDocumentDto,
    DocumentService
} from '../../../../core/services/document.service'; // adjust path
import { LawyerService } from '../../../../core/services/lawyer.service';
// import { CaseDetailComponent } from "../case-details/case-detail.component";
import { EditCaseRequest } from '../../../../core/models/Case/EditCaseResAndReq';
@Component({
  selector: 'app-add-case',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    UiStepperComponent,
    BasicInformationComponent,
    ClientInformationComponent,
    UiWizardFooterComponent,
    CaseDetailsComponent,
    DocumentsComponent,
  ],
  templateUrl: './add-case.html',
  styleUrl: './add-case.css',
})
export class AddCaseComponent {
  private caseService = inject(CaseService);
  private documentService = inject(DocumentService);
  private clientService = inject(ClientService);
  private lawyerService = inject(LawyerService);

  private route = inject(Router);
  private activatedRoute = inject(ActivatedRoute);

  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);
  caseId = signal<string | null>(null);

  isEditMode = signal(false);
  isLoadingCase = signal(false);

  selectedExistingClient = signal<ClientResponseData | null>(null);

  constructor() {
    const editId = this.activatedRoute.snapshot.paramMap.get('id');

    if (editId) {
      this.isEditMode.set(true);
      this.caseId.set(editId);
      this.loadCaseForEdit(editId);
    }
  }

  editClientName = signal<string | null>(null);
  // private loadCaseForEdit(id: string): void {

  //   this.isLoadingCase.set(true);

  //   this.caseService.GetCaseById(id).subscribe({
  //     next: (res) => {

  //       this.isLoadingCase.set(false);

  //       const c = res.data;

  //       this.basicInformationForm.patchValue({
  //         title: c.title,
  //         type: c.type,
  //         riskLevel: c.riskLevel,
  //         status: c.status,
  //         startDate: c.startDate,
  //         endDate:c.endDate,
  //         archiveNumber: '', // TODO: no backend field for this yet
  //         description: c.description,
  //         notes: c.notes ?? ''
  //       });
  //      this.editClientName.set(c.clientName);

  //       // TODO: steps 2–4 (client, court/claim/parties/lawyer, documents) have
  //       // no update endpoints yet, so they're intentionally NOT pre-filled here.
  //       // Re-submitting those steps in edit mode would currently call `add`
  //       // again and likely create duplicates rather than update — revisit once
  //       // update endpoints exist for CaseParty, CaseAssignment, Court, Claim, Document.
  //     },
  //     error: (err) => {
  //       this.isLoadingCase.set(false);
  //       this.errorMessage.set('تعذر تحميل بيانات القضية للتعديل');
  //       console.error(err);
  //     }
  //   });
  // }

  // ADD near editClientName
  editParties = signal<CasePartyDto[]>([]);
  editClaim = signal<CaseClaimSummary | null>(null);
  editCourt = signal<CourtDto | null>(null);
  editSessions = signal<SessionDto[]>([]);
  assignedClients = signal<AssignedClientResponse[]>([]);
  assignedLawyers = signal<AssignedLawyerResponse[]>([]);
  editLawyersOptions = signal<{ value: string; label: string }[]>([]);
  selectedLawyerForEdit = signal<string | null>(null);
  isAddingClient = signal(false);
  isAssigningLawyer = signal(false);
  removingAssignmentId = signal<string | null>(null);

  isEditingCourt = signal(false);
  isSavingCourt = signal(false);
  isEditingClaim = signal(false);
  isSavingClaim = signal(false);
  isDeletingSession = signal<string | null>(null);

  editingPartyId = signal<string | null>(null);
  savingPartyId = signal<string | null>(null);
  deletingPartyId = signal<string | null>(null);
  showAddPartyForm = signal(false);

  // AFTER
  private loadCaseForEdit(id: string): void {
    this.isLoadingCase.set(true);

    this.caseService.GetCaseById(id).subscribe({
      next: (res) => {
        this.isLoadingCase.set(false);

        const c = res.data;

        this.basicInformationForm.patchValue({
          title: c.title,
          type: c.type,
          riskLevel: c.riskLevel,
          status: c.status,
          // startDate: c.startDate,
          startDate: this.formatDateForInput(c.startDate),
          endDate: this.formatDateForInput(c.endDate),
          archiveNumber: '',
          description: c.description,
          notes: c.notes ?? '',
        });

        this.editClientName.set(c.clientName);

        this.loadRemainingEditData(id);
      },
      error: (err) => {
        this.isLoadingCase.set(false);
        this.errorMessage.set('تعذر تحميل بيانات القضية للتعديل');
        console.error(err);
        this.route.navigate(['/cases/not-found']);
      },
    });

    // this.caseService.GetCaseDetails(id).subscribe({
    //   next: (res) => {
    //     this.editParties.set(res.data.parties ?? []);
    //     this.editClaim.set(res.data.claim ?? null);
    //     // this.editCourtName.set(res.data.courtName ?? null);
    //   },
    //   error: (err) => {
    //     console.error(err);
    //   }
    // });

    //   this.courtService.GetCourtByCaseId(id).subscribe({
    //   next: (res) => {
    //     this.editCourtName.set(res.data.name);
    //     this.editCourtLocation.set(res.data.location);
    //   },
    //   error: (err) => {
    //     // No court added yet for this case — not necessarily an error, just empty.
    //     console.error(err);
    //   }
    // });

    // this.sessionService.GetSessionsByCaseId(id).subscribe({
    //   next: (res) => this.editSessions.set(res.data),
    //   error: (err) => console.error(err)
    // });

    //   // TODO: step 4 (documents) still not loaded — next up.
    //   this.documentService.GetDocumentsByCaseId(id).subscribe({
    //   next: (res) => {this.editDocuments.set(res.data)
    //     console.log(res.data)
    //   },
    //   error: (err) => console.error(err)
    // });
  }

  private loadRemainingEditData(id: string): void {
    this.caseService.GetCaseDetails(id).subscribe({
      next: (res) => {
        this.editParties.set(res.data.parties ?? []);
        this.editClaim.set(res.data.claim ?? null);
      },
      error: (err) => console.error(err),
    });

    this.courtService.GetCourtByCaseId(id).subscribe({
      next: (res) => {
        this.editCourt.set(res.data);
        this.patchCourtEditForm(res.data);
      },
      error: (err) => console.error(err),
    });

    this.sessionService.GetSessionsByCaseId(id).subscribe({
      next: (res) => this.editSessions.set(res.data),
      error: (err) => console.error(err),
    });

    this.documentService.GetDocumentsByCaseId(id).subscribe({
      next: (res) => this.editDocuments.set(res.data),
      error: (err) => console.error(err),
    });

    this.loadAssignments(id);
    this.loadLawyersForEdit();
  }

  private loadAssignments(id: string): void {
    this.caseService.GetAssignedClientsByCaseId(id).subscribe({
      next: (res) => this.assignedClients.set(res.data),
      error: (err) => console.error(err),
    });

    this.caseService.GetAssignedLawyersByCaseId(id).subscribe({
      next: (res) => this.assignedLawyers.set(res.data),
      error: (err) => console.error(err),
    });
  }

  private loadLawyersForEdit(): void {
    this.lawyerService.GetLawyersList().subscribe({
      next: (res) => {
        this.editLawyersOptions.set(
          res.data.map((l: LawyersList) => ({ value: l.id, label: l.name })),
        );
      },
      error: (err) => console.error(err),
    });
  }

  sessionStatusLabel(status: number): string {
    const map: Record<number, string> = {
      1: 'مجدولة',
      2: 'مكتملة',
      3: 'ملغاة',
      4: 'مؤجلة',
    };
    return map[status] ?? 'غير محدد';
  }

  sessionTypeLabel(type: number): string {
    const map: Record<number, string> = {
      1: 'جلسة محكمة',
      2: 'اجتماع عميل',
      3: 'استشارة',
      4: 'متابعة',
      5: 'أخرى',
    };
    return map[type] ?? 'غير محدد';
  }

  private fb = inject(FormBuilder);

  currentStep = signal(0);

  steps: WizardStep[] = [
    {
      title: 'المعلومات الأساسية',
    },
    {
      title: 'معلومات العميل',
    },
    {
      title: 'تفاصيل القضية  ',
    },
    {
      title: 'المستندات',
    },
  ];

  // Step 1
  basicInformationForm = this.fb.group({
    number: ['#AUTO'],

    title: ['', Validators.required],

    type: ['', Validators.required],

    status: this.fb.control<number | null>(1, Validators.required),

    // status:['', Validators.required] ,

    riskLevel: ['', Validators.required],

    startDate: ['', Validators.required],
    endDate: [''],

    court: [''],

    archiveNumber: [''],

    description: [''],

    notes: [''],
  });

  // Step 2
  executionDocumentForm = this.fb.group({
    clientStatus: ['new', Validators.required],

    fullName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],

    nationalId: ['', [Validators.required, Validators.pattern(/^\d{13}$/)]],

    phoneNumber: ['', [Validators.required, Validators.pattern(/^01[0125]\d{8}$/)]],

    email: ['', [Validators.email]],

    address: ['', [Validators.maxLength(250)]],

    governorate: ['', Validators.required],

    birthDate: ['', Validators.required],

    gender: ['', Validators.required],

    jobTitle: ['', Validators.maxLength(100)],

    employer: ['', Validators.maxLength(100)],

    maritalStatus: ['', Validators.required],

    notes: ['', Validators.maxLength(1000)],

    sendWelcomeEmail: [false],
  });

  // Step 3
  // caseDetailsForm=this.fb.group([])
  caseDetailsForm = this.fb.group({
    // Parties
    plaintiff: ['', Validators.required],
    defendant: ['', Validators.required],
    otherParties: [''],

    // Lawsuit
    subject: ['', Validators.required],
    facts: ['', Validators.required],
    requests: [''],
    disputedAmount: [0],
    priority: ['Medium'],

    // Court
    courtName: ['', Validators.required],
    courtLocation: [''],
    circuitNumber: [''],
    judgeName: [''],
    firstSessionDate: [''],
    firstSessionTime: [''],
    firstSessionEndTime: [''],
    memorandumDate: [''],

    // Lawyer
    responsibleLawyer: ['', Validators.required],
    currentLawyer: [false],

    // Notes
    internalNotes: [''],
  });

  documentsForm = this.fb.group({
    documents: this.fb.control<File[]>([]),
  });

  courtEditForm = this.fb.group({
    name: ['', Validators.required],
    location: [''],
  });

  claimEditForm = this.fb.group({
    subject: ['', Validators.required],
    facts: ['', Validators.required],
    requests: [''],
    amount: [0],
  });

  partyEditForm = this.fb.group({
    name: ['', Validators.required],
    role: [''],
  });
  //  caseDetailsForm = this.fb.group({

  //   // Parties
  //   plaintiff: ['', Validators.required],
  //   defendant: ['', Validators.required],
  //   otherParties: [''],

  //   // Lawsuit
  //   subject: ['', Validators.required],
  //   facts: ['', Validators.required],
  //   requests: [''],
  //   disputedAmount: [0],

  //   // Court
  //   courtName: ['', Validators.required],
  //   circuitNumber: [''],
  //   judgeName: [''],
  //   firstSessionDate: [''],
  //   firstSessionTime: [''],
  //   memorandumDate: [''],

  //   // Lawyer
  //   responsibleLawyer: ['', Validators.required],
  //   currentLawyer: [true],

  //   // Notes
  //   internalNotes: ['']

  // });

  // Step 4
  attachmentsForm = this.fb.group({});

  // next(): void {

  //   if (this.currentStep() < this.steps.length - 1) {

  //     this.currentStep.update(step => step + 1);

  //   }

  // }

  // next(): void {

  //   console.log(this.currentStep())
  //   switch (this.currentStep()) {

  //     case 0:

  //       if (this.basicInformationForm.invalid) {

  //         this.basicInformationForm.markAllAsTouched();
  //         return;

  //       }

  //       break;

  //     case 1:

  //       if (this.executionDocumentForm.invalid) {

  //         this.executionDocumentForm.markAllAsTouched();
  //         return;

  //       }
  //       break;
  //        case 2:

  //       if (this.executionDocumentForm.invalid) {

  //         this.caseDetailsForm.markAllAsTouched();
  //               this.currentStep.update(step => step + 1);

  //         return;

  //       }

  //       break;

  //       default:
  //         console.log(this.currentStep())
  //       break;

  //   }

  //   if (this.currentStep() < this.steps.length - 1) {

  //     this.currentStep.update(step => step + 1);

  //   }

  // }

  existingClientId = signal<string | null>(null);
  onClientSelected(clientId: string | null): void {
    this.existingClientId.set(clientId);
  }
  onClientSelectObject(client: ClientResponseData | null): void {
    this.selectedExistingClient.set(client);
  }

  editDocuments = signal<CaseDocumentDto[]>([]);

  onDeleteDocument(documentId: string): void {
    const confirmed = confirm('هل تريد حذف هذا المستند؟');
    if (!confirmed) return;

    this.documentService.DeleteDocument(documentId).subscribe({
      next: () => {
        this.editDocuments.update((docs) => docs.filter((d) => d.id !== documentId));
      },
      error: (err) => {
        console.error(err);
        alert('حدث خطأ أثناء حذف المستند — تأكد من أن نقطة النهاية متاحة.');
      },
    });
  }

  // AFTER
  async next(): Promise<void> {
    console.log(this.caseId());
    // console.log(this.submitBasicInformation())
    // console.log(this.submitClientInformation())
    // console.log(this.submitCaseDetails())
    this.errorMessage.set(null);

    switch (this.currentStep()) {
      case 0:
        if (this.basicInformationForm.invalid) {
          this.basicInformationForm.markAllAsTouched();
          return;
        }
        // this.editBasicInformation();
        // this.submitBasicInformation();
        // return; // step advances inside the subscribe callback
        // this.currentStep.update(step => step + 1);

        break;
      // case 1:
      //   const clientStatus = this.executionDocumentForm.controls.clientStatus.value;

      //   if (clientStatus === 'existing') {
      //     if (!this.existingClientId()) {
      //       this.errorMessage.set('يرجى اختيار عميل موجود');
      //       return;
      //     }
      //   } else if (this.executionDocumentForm.invalid) {
      //     this.executionDocumentForm.markAllAsTouched();
      //     return;
      //   }

      //   this.submitClientInformation();
      //   break

      //   return; // step advances inside the subscribe

      //   if (this.executionDocumentForm.invalid) {
      //     this.executionDocumentForm.markAllAsTouched();
      //     // return;
      //   }
      //   // TODO: no "create client" endpoint available yet — only assign-client
      //   // (which needs an existing clientId). Wire up once that endpoint exists.
      //   this.currentStep.update(step => step + 1);
      //   // return;
      //   break

      case 1:
        if (this.isEditMode()) {
          // Read-only in edit mode — nothing to validate or submit yet.
          break;
        }

        const clientStatus = this.executionDocumentForm.controls.clientStatus.value;

        if (clientStatus === 'existing') {
          if (!this.existingClientId()) {
            this.errorMessage.set('يرجى اختيار عميل موجود');
            return;
          }
        } else if (this.executionDocumentForm.invalid) {
          this.executionDocumentForm.markAllAsTouched();

          return;
        } else if (await this.isClientExists()) {
          console.log(await this.isClientExists());
          this.executionDocumentForm.controls.nationalId.setErrors({ clientExists: true });
          this.errorMessage.set('هذا العميل موجود بالفعل، يرجى اختياره من العملاء الحاليين.');

          return;
        }

        // this.submitClientInformation();
        break;

      case 2:
        if (this.isEditMode()) {
          // Read-only in edit mode — nothing to validate or submit yet.
          break;
        }

        if (this.caseDetailsForm.invalid) {
          this.caseDetailsForm.markAllAsTouched();
          return;
        }
        // this.submitCaseDetails();
        // this.currentStep.update(step => step + 1);

        // return; // step advances inside the subscribe callback
        break;
      // case 3:
      //   this.submitDocuments();
      //   return;
      //   break

      default:
        break;
    }

    console.log(this.caseDetailsForm.errors);
    console.log(this.caseDetailsForm.value);

    if (this.currentStep() < this.steps.length - 1) {
      this.currentStep.update((step) => step + 1);
    }
  }

  private async isClientExists(): Promise<boolean> {
    let term = this.executionDocumentForm.controls.nationalId.value ?? '';

    try {
      const res = await firstValueFrom(this.clientService.SearchClient(term));

      return (res.data?.length ?? 0) > 0;
    } catch (error) {
      console.error('Failed to search client', error);
      return false;
    }
  }

  previous(): void {
    if (this.currentStep() > 0) {
      this.currentStep.update((step) => step - 1);
    }
  }

  saveDraft(): void {
    let value: number | null = 0;
    this.basicInformationForm.patchValue({ status: 0 }); // Set status to "Draft"

    this.submitBasicInformation();

    this.route.navigate(['/cases']);
  }

  createCase(): void {
    if (this.isSubmitting()) {
      return;
    }

    this.submitBasicInformation();
    // this.submitDocuments();

    // const request = {

    //   ...this.basicInformationForm.getRawValue(),

    //   ...this.executionDocumentForm.getRawValue(),

    //   ...this.caseDetailsForm.getRawValue(),

    //   ...this.attachmentsForm.getRawValue()

    // };

    // console.log(request);
    console.log('Creating case with request:', this.caseId());
    // this.caseService.createCase(request).subscribe(...);
  }

  // ADD
  private submitBasicInformation(): void {
    const raw = this.basicInformationForm.getRawValue();

    let payload = {
      title: raw.title!,
      type: raw.type!,
      riskLevel: raw.riskLevel!,
      status: raw.status,
      startDate: raw.startDate!,
      endDate: raw.endDate,
      notes: raw.notes ?? '',
      description: raw.description ?? '',
    };

    console.log('Submitting basic information with payload:', payload);

    //  payload = {
    //   title: "hello"!,
    //   type: "عقارى"!,
    //   riskLevel: "high"!,
    //   status: 1,
    //   startDate: raw.startDate!,
    //   notes: raw.notes ?? '',
    //   description: raw.description ?? ''
    // };

    this.isSubmitting.set(true);

    if (this.isEditMode()) {
      if (!this.caseId()) return;
      this.editBasicInformation();
      return;
    }

    this.caseService.AddCase(payload).subscribe({
      next: (res) => {
        // this.isSubmitting.set(false);
        this.caseId.set(res.data.id);
        // this.currentStep.update(step => step + 1);

        if (this.currentStep() >= 1) {
          this.submitClientInformation();
        }

        if (this.currentStep() >= 2) {
          this.submitCaseDetails();
        }

        if (this.currentStep() >= 3) {
          this.submitDocuments();
        }
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set('حدث خطأ أثناء حفظ بيانات القضية');
        console.error(err);
      },
    });
  }

  private editBasicInformation(): void {
    const raw = this.basicInformationForm.getRawValue();

    const payload: EditCaseRequest = {
      id: this.caseId()!,
      title: raw.title!,
      type: raw.type!,
      riskLevel: raw.riskLevel!,
      status: raw.status!,
      startDate: raw.startDate!,
      endDate: raw.endDate, // TODO: no endDate control in the form yet — add one if needed
      notes: raw.notes ?? '',
      description: raw.description ?? '',
    };

    this.isSubmitting.set(true);

    this.caseService.EditCase(payload).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.submitDocuments();
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set('حدث خطأ أثناء تحديث بيانات القضية');
        console.error(err);
      },
    });
  }

  private formatDateForInput(date: string | null): string | null {
    if (!date) return null;

    return date.split('T')[0];
  }

  private formatTimeForInput(dateTime: string | null): string | null {
    if (!dateTime) return null;

    return dateTime.substring(11, 16);
  }

  // ADD
  private submitClientInformation(): void {
    const caseId = this.caseId();

    if (!caseId) {
      this.errorMessage.set('لم يتم إنشاء القضية بعد');
      return;
    }

    const clientStatus = this.executionDocumentForm.controls.clientStatus.value;

    this.isSubmitting.set(true);

    if (clientStatus === 'existing') {
      const clientId = this.existingClientId()!;

      this.caseService.AssignClient({ caseId, clientId }).subscribe({
        next: () => {
          // this.isSubmitting.set(false);
          console.log('Client assigned successfully');
          // this.currentStep.update(step => step + 1);
        },
        error: (err) => {
          // this.isSubmitting.set(false);
          this.errorMessage.set('حدث خطأ أثناء ربط العميل بالقضية');
          console.error(err);
        },
      });
    } else if (clientStatus === 'new') {
      const raw = this.executionDocumentForm.getRawValue();

      const payload = {
        name: raw.fullName!,
        nationalId: raw.nationalId!,
        phone: raw.phoneNumber!,
        email: raw.email ?? '',
        address: raw.address ?? '',
        city: raw.governorate!, // TODO: confirm governorate -> city mapping
        dateOfBirth: raw.birthDate!,
        gender: raw.gender!,
        occupation: raw.jobTitle ?? '',
        employer: raw.employer ?? '',
        maritalStatus: raw.maritalStatus!,
        notes: raw.notes ?? '',
        sendInvite: raw.sendWelcomeEmail ?? false,
      };

      console.log('Submitting new client with payload:', payload);

      this.clientService.AddClient(payload).subscribe({
        next: (res) => {
          const newClientId = res.data.id;

          this.caseService.AssignClient({ caseId, clientId: newClientId }).subscribe({
            next: () => {
              // this.isSubmitting.set(false);
            },
            error: (err) => {
              this.isSubmitting.set(false);
              this.errorMessage.set('تم إنشاء العميل لكن حدث خطأ أثناء ربطه بالقضية');
              console.error(err);
            },
          });
        },
        error: (err) => {
          this.isSubmitting.set(false);
          this.errorMessage.set('حدث خطأ أثناء إنشاء العميل');
          console.error(err);
        },
      });
    } else {
      // TODO: clientStatus === 'both' — behavior still undefined
      this.isSubmitting.set(false);
      this.errorMessage.set('هذا الخيار غير مدعوم حاليًا');
    }
  }

  onLawyerSelectChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.selectedLawyerForEdit.set(value || null);
  }

  addClientInEditMode(): void {
    const caseId = this.caseId();

    if (!caseId) {
      this.errorMessage.set('لم يتم تحميل القضية بعد');
      return;
    }

    const clientStatus = this.executionDocumentForm.controls.clientStatus.value;

    this.isAddingClient.set(true);
    this.errorMessage.set(null);

    if (clientStatus === 'existing') {
      const clientId = this.existingClientId();

      if (!clientId) {
        this.isAddingClient.set(false);
        this.errorMessage.set('يرجى اختيار عميل موجود');
        return;
      }

      this.caseService.AssignClient({ caseId, clientId }).subscribe({
        next: () => {
          this.isAddingClient.set(false);
          this.refreshAssignedClients(caseId);
          this.clearClientForm();
        },
        error: (err) => {
          this.isAddingClient.set(false);
          this.errorMessage.set('حدث خطأ أثناء ربط العميل بالقضية');
          console.error(err);
        },
      });
    } else if (clientStatus === 'new') {
      if (this.executionDocumentForm.invalid) {
        this.isAddingClient.set(false);
        this.executionDocumentForm.markAllAsTouched();
        return;
      }

      const raw = this.executionDocumentForm.getRawValue();

      const payload = {
        name: raw.fullName!,
        nationalId: raw.nationalId!,
        phone: raw.phoneNumber!,
        email: raw.email ?? '',
        address: raw.address ?? '',
        city: raw.governorate!,
        dateOfBirth: raw.birthDate!,
        gender: raw.gender!,
        occupation: raw.jobTitle ?? '',
        employer: raw.employer ?? '',
        maritalStatus: raw.maritalStatus!,
        notes: raw.notes ?? '',
        sendInvite: raw.sendWelcomeEmail ?? false,
      };

      this.clientService.AddClient(payload).subscribe({
        next: (res) => {
          this.caseService.AssignClient({ caseId, clientId: res.data.id }).subscribe({
            next: () => {
              this.isAddingClient.set(false);
              this.refreshAssignedClients(caseId);
              this.clearClientForm();
            },
            error: (err) => {
              this.isAddingClient.set(false);
              this.errorMessage.set('تم إنشاء العميل لكن حدث خطأ أثناء ربطه بالقضية');
              console.error(err);
            },
          });
        },
        error: (err) => {
          this.isAddingClient.set(false);
          this.errorMessage.set('حدث خطأ أثناء إنشاء العميل');
          console.error(err);
        },
      });
    } else {
      this.isAddingClient.set(false);
      this.errorMessage.set('هذا الخيار غير مدعوم حاليًا');
    }
  }

  assignLawyerInEditMode(): void {
    const caseId = this.caseId();
    const lawyerId = this.selectedLawyerForEdit();

    if (!caseId) {
      this.errorMessage.set('لم يتم تحميل القضية بعد');
      return;
    }

    if (!lawyerId) {
      this.errorMessage.set('يرجى اختيار محامي');
      return;
    }

    this.isAssigningLawyer.set(true);
    this.errorMessage.set(null);

    this.caseService.AssignLawyer({ caseId, lawyerId, notes: '' }).subscribe({
      next: () => {
        this.isAssigningLawyer.set(false);
        this.selectedLawyerForEdit.set(null);
        this.refreshAssignedLawyers(caseId);
      },
      error: (err) => {
        this.isAssigningLawyer.set(false);
        this.errorMessage.set('حدث خطأ أثناء تعيين المحامي');
        console.error(err);
      },
    });
  }

  removeAssignedClient(assignmentId: string): void {
    this.unassignAssignment(assignmentId, 'client');
  }

  removeAssignedLawyer(assignmentId: string): void {
    this.unassignAssignment(assignmentId, 'lawyer');
  }

  private unassignAssignment(assignmentId: string, type: 'client' | 'lawyer'): void {
    if (this.removingAssignmentId() !== null) return;

    this.removingAssignmentId.set(assignmentId);
    this.errorMessage.set(null);

    this.caseService.UnassignAssignment(assignmentId).subscribe({
      next: () => {
        this.removingAssignmentId.set(null);
        if (type === 'client') {
          this.assignedClients.update((list) =>
            list.filter((a) => a.assignmentId !== assignmentId),
          );
        } else {
          this.assignedLawyers.update((list) =>
            list.filter((a) => a.assignmentId !== assignmentId),
          );
        }
      },
      error: (err) => {
        this.removingAssignmentId.set(null);
        this.errorMessage.set('حدث خطأ أثناء إزالة العنصر');
        console.error(err);
      },
    });
  }

  private refreshAssignedClients(caseId: string): void {
    this.caseService.GetAssignedClientsByCaseId(caseId).subscribe({
      next: (res) => this.assignedClients.set(res.data),
      error: (err) => console.error(err),
    });
  }

  private refreshAssignedLawyers(caseId: string): void {
    this.caseService.GetAssignedLawyersByCaseId(caseId).subscribe({
      next: (res) => this.assignedLawyers.set(res.data),
      error: (err) => console.error(err),
    });
  }

  private clearClientForm(): void {
    this.existingClientId.set(null);
    this.selectedExistingClient.set(null);

    this.executionDocumentForm.patchValue({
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
    });
    this.executionDocumentForm.reset({ clientStatus: 'new' });
  }

  courtService = inject(CourtService);
  claimService = inject(ClaimService);
  sessionService = inject(SessionService);

  private patchCourtEditForm(court: CourtDto | null): void {
    this.courtEditForm.patchValue({
      name: court?.name ?? '',
      location: court?.location ?? '',
    });
  }

  startEditCourt(): void {
    this.patchCourtEditForm(this.editCourt());
    this.isEditingCourt.set(true);
    this.errorMessage.set(null);
  }

  cancelEditCourt(): void {
    this.isEditingCourt.set(false);
    this.patchCourtEditForm(this.editCourt());
  }

  saveCourt(): void {
    const caseId = this.caseId();
    if (!caseId) {
      this.errorMessage.set('لم يتم تحميل القضية بعد');
      return;
    }

    if (this.courtEditForm.invalid) {
      this.courtEditForm.markAllAsTouched();
      return;
    }

    const raw = this.courtEditForm.getRawValue();

    if (this.isSavingCourt()) return;
    this.isSavingCourt.set(true);
    this.errorMessage.set(null);

    const existing = this.editCourt();

    const complete = () => {
      this.isSavingCourt.set(false);
      this.isEditingCourt.set(false);
      this.courtService.GetCourtByCaseId(caseId).subscribe({
        next: (res) => {
          this.editCourt.set(res.data);
          this.patchCourtEditForm(res.data);
        },
        error: (err) => console.error(err),
      });
    };

    if (existing) {
      this.courtService
        .EditCourt({
          id: existing.id,
          name: raw.name!,
          location: raw.location ?? null,
        })
        .subscribe({
          next: complete,
          error: (err) => {
            this.isSavingCourt.set(false);
            this.errorMessage.set('حدث خطأ أثناء تحديث بيانات المحكمة');
            console.error(err);
          },
        });
    } else {
      this.courtService
        .AddCourt({
          caseId,
          name: raw.name!,
          location: raw.location ?? '',
        })
        .subscribe({
          next: complete,
          error: (err) => {
            this.isSavingCourt.set(false);
            this.errorMessage.set('حدث خطأ أثناء إضافة بيانات المحكمة');
            console.error(err);
          },
        });
    }
  }

  startEditClaim(): void {
    const claim = this.editClaim();
    this.claimEditForm.patchValue({
      subject: claim?.subject ?? '',
      facts: claim?.facts ?? '',
      requests: claim?.requests ?? '',
      amount: claim?.amount ?? 0,
    });
    this.isEditingClaim.set(true);
    this.errorMessage.set(null);
  }

  cancelEditClaim(): void {
    this.isEditingClaim.set(false);
    const claim = this.editClaim();
    this.claimEditForm.patchValue({
      subject: claim?.subject ?? '',
      facts: claim?.facts ?? '',
      requests: claim?.requests ?? '',
      amount: claim?.amount ?? 0,
    });
  }

  saveClaim(): void {
    const caseId = this.caseId();
    if (!caseId) {
      this.errorMessage.set('لم يتم تحميل القضية بعد');
      return;
    }

    if (this.claimEditForm.invalid) {
      this.claimEditForm.markAllAsTouched();
      return;
    }

    const raw = this.claimEditForm.getRawValue();

    if (this.isSavingClaim()) return;
    this.isSavingClaim.set(true);
    this.errorMessage.set(null);

    // Note: backend EditClaimCommandHandler matches by CaseId, so `id` is the caseId.
    const existing = this.editClaim();

    const complete = () => {
      this.isSavingClaim.set(false);
      this.isEditingClaim.set(false);
      this.caseService.GetCaseDetails(caseId).subscribe({
        next: (res) => this.editClaim.set(res.data.claim ?? null),
        error: (err) => console.error(err),
      });
    };

    if (existing) {
      this.claimService
        .EditClaim({
          id: caseId,
          subject: raw.subject!,
          facts: raw.facts!,
          requests: raw.requests ?? '',
          amount: raw.amount ?? 0,
        })
        .subscribe({
          next: complete,
          error: (err) => {
            this.isSavingClaim.set(false);
            this.errorMessage.set('حدث خطأ أثناء تحديث بيانات المطالبة');
            console.error(err);
          },
        });
    } else {
      this.claimService
        .AddClaim({
          caseId,
          subject: raw.subject!,
          facts: raw.facts!,
          requests: raw.requests ?? '',
          amount: raw.amount ?? 0,
        })
        .subscribe({
          next: complete,
          error: (err) => {
            this.isSavingClaim.set(false);
            this.errorMessage.set('حدث خطأ أثناء إضافة بيانات المطالبة');
            console.error(err);
          },
        });
    }
  }

  goToAddSession(): void {
    const caseId = this.caseId();
    if (!caseId) return;
    this.route.navigate(['/sessions/add'], { queryParams: { caseId } });
  }

  goToEditSession(sessionId: string): void {
    const caseId = this.caseId();
    if (!caseId) return;
    this.route.navigate(['/sessions/edit', sessionId], { queryParams: { caseId } });
  }

  removeSession(sessionId: string): void {
    const confirmed = confirm('هل تريد حذف هذه الجلسة؟ سيتم فك ربط المستندات المرتبطة بها.');
    if (!confirmed) return;

    if (this.isDeletingSession() !== null) return;
    this.isDeletingSession.set(sessionId);
    this.errorMessage.set(null);

    this.sessionService.DeleteSession(sessionId).subscribe({
      next: () => {
        this.isDeletingSession.set(null);
        this.editSessions.update((list) => list.filter((s) => s.id !== sessionId));
      },
      error: (err) => {
        this.isDeletingSession.set(null);
        this.errorMessage.set('حدث خطأ أثناء حذف الجلسة');
        console.error(err);
      },
    });
  }

  startAddParty(): void {
    this.cancelEditParty();
    this.partyEditForm.reset({ name: '', role: '' });
    this.showAddPartyForm.set(true);
    this.errorMessage.set(null);
  }

  startEditParty(party: CasePartyDto): void {
    this.showAddPartyForm.set(false);
    this.partyEditForm.patchValue({
      name: party.name,
      role: party.role,
    });
    this.editingPartyId.set(party.id ?? null);
    this.errorMessage.set(null);
  }

  cancelEditParty(): void {
    this.editingPartyId.set(null);
    this.showAddPartyForm.set(false);
    this.partyEditForm.reset({ name: '', role: '' });
  }

  saveParty(partyId: string | null): void {
    const caseId = this.caseId();
    if (!caseId) {
      this.errorMessage.set('لم يتم تحميل القضية بعد');
      return;
    }

    if (this.partyEditForm.invalid) {
      this.partyEditForm.markAllAsTouched();
      return;
    }

    const raw = this.partyEditForm.getRawValue();
    const guard = partyId ?? 'new';

    if (this.savingPartyId() !== null) return;
    this.savingPartyId.set(guard);
    this.errorMessage.set(null);

    const complete = () => {
      this.savingPartyId.set(null);
      this.editingPartyId.set(null);
      this.showAddPartyForm.set(false);
      this.partyEditForm.reset({ name: '', role: '' });
      this.refreshEditParties(caseId);
    };

    if (partyId) {
      this.caseService
        .EditCaseParty({
          id: partyId,
          name: raw.name!,
          role: raw.role ?? '',
        })
        .subscribe({
          next: complete,
          error: (err) => {
            this.savingPartyId.set(null);
            this.errorMessage.set('حدث خطأ أثناء تعديل الطرف');
            console.error(err);
          },
        });
    } else {
      this.caseService
        .AddCaseParty({
          caseId,
          parties: [{ name: raw.name!, role: raw.role ?? '' }],
        })
        .subscribe({
          next: complete,
          error: (err) => {
            this.savingPartyId.set(null);
            this.errorMessage.set('حدث خطأ أثناء إضافة الطرف');
            console.error(err);
          },
        });
    }
  }

  removeParty(partyId: string): void {
    const confirmed = confirm('هل تريد حذف هذا الطرف؟');
    if (!confirmed) return;

    if (this.deletingPartyId() !== null) return;
    this.deletingPartyId.set(partyId);
    this.errorMessage.set(null);

    this.caseService.DeleteCaseParty(partyId).subscribe({
      next: () => {
        this.deletingPartyId.set(null);
        this.editParties.update((list) => list.filter((p) => p.id !== partyId));
      },
      error: (err) => {
        this.deletingPartyId.set(null);
        this.errorMessage.set('حدث خطأ أثناء حذف الطرف');
        console.error(err);
      },
    });
  }

  private refreshEditParties(caseId: string): void {
    this.caseService.GetCasePartiesByCaseId(caseId).subscribe({
      next: (res) => this.editParties.set(res.data),
      error: (err) => console.error(err),
    });
  }

  private submitCaseDetails(): void {
    const caseId = this.caseId();

    if (!caseId) {
      this.errorMessage.set('لم يتم إنشاء القضية بعد');
      return;
    }

    const raw = this.caseDetailsForm.getRawValue();

    const partyPayload = {
      caseId,
      parties: [
        { name: raw.plaintiff!, role: 'مدعى' },
        { name: raw.defendant!, role: 'مدعى عليه' },
        { name: raw.judgeName ?? '', role: 'قاضى' },
        { name: raw.otherParties ?? '', role: 'أطراف أخرى' },
      ],
    };

    const lawyerPayload = {
      caseId,
      lawyerId: raw.responsibleLawyer!,
      notes: raw.internalNotes ?? '',
    };

    const courtPayload = {
      caseId,
      name: raw.courtName!,
      location: raw.courtLocation ?? '',
    };

    const claimPayload = {
      caseId,
      subject: raw.subject!,
      facts: raw.facts!,
      requests: raw.requests ?? '',
      amount: raw.disputedAmount ?? 0,
    };

    const calls = [
      this.caseService.AddCaseParty(partyPayload),
      this.caseService.AssignLawyer(lawyerPayload),
      this.courtService.AddCourt(courtPayload),
      this.claimService.AddClaim(claimPayload),
    ];

    // Only create a session if the user actually filled in a first-session date —
    // otherwise skip it, since date/startAt/endAt are effectively required on
    // the Session/add payload and we shouldn't send empty/garbage datetimes.
    if (raw.firstSessionDate) {
      // const startAt = this.combineDateAndTime(raw.firstSessionDate, raw.firstSessionTime);

      const startAt = this.combineDateAndTime(raw.firstSessionDate, raw.firstSessionTime);
      const endAt = raw.firstSessionEndTime
        ? this.combineDateAndTime(raw.firstSessionDate, raw.firstSessionEndTime)
        : startAt; // fallback if no end time given

      const sessionPayload = {
        caseId,
        number: '', // TODO: no form control for session number — confirm if needed
        date: raw.firstSessionDate,
        startAt,
        endAt, // TODO: no separate end-time control in the form yet
        notes: raw.internalNotes ?? '',
        title: 'الجلسة الأولى',

        type: SessionType.CourtSession,
        location: raw.courtLocation ?? '',
        status: SessionStatus.Scheduled,
      };

      calls.push(this.sessionService.AddSession(sessionPayload) as any);
    }

    this.isSubmitting.set(true);

    forkJoin(calls).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        // this.currentStep.update(step => step + 1);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set('حدث خطأ أثناء حفظ تفاصيل القضية');
        console.error(err);
      },
    });
  }
  private combineDateAndTime(date: string, time: string | null): string {
    if (!time) {
      return new Date(date).toISOString();
    }

    // date: 'YYYY-MM-DD', time: 'HH:mm' (from <input type="time">)
    return new Date(`${date}T${time}`).toISOString();
  }

  onDocumentsChange(files: File[]): void {
    this.documentsForm.patchValue({ documents: files });
  }

  private submitDocuments(): void {
    const caseId = this.caseId();

    if (!caseId) {
      this.errorMessage.set('لم يتم إنشاء القضية بعد');
      return;
    }

    //  if (this.isSubmitting()) {
    //   return;
    // }

    const files = this.documentsForm.getRawValue().documents ?? [];

    if (files.length === 0) {
      console.warn('No files selected — skipping upload', this.documentsForm.getRawValue());
      this.errorMessage.set('لم يتم اختيار أي ملف للرفع');
      this.finishWizard();
      return;
    }

    this.isSubmitting.set(true);

    let payload: AddDocumentRequestWithConfidential = {
      caseId: caseId,
      isConfidential: false,
      file: files[0],
    };

    const uploads = files.map((file) => {
      payload = {
        caseId: caseId,
        isConfidential: false,
        file: file,
      };
      return this.documentService.UploadDocument(payload);
    });

    forkJoin(uploads).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.finishWizard();
      },
      error: (err) => {
        console.log(err);
        this.isSubmitting.set(false);
        this.errorMessage.set('حدث خطأ أثناء رفع المستندات');
        console.error(err);
      },
    });
  }

  private finishWizard(): void {
    console.log('Case creation complete', this.caseId());
    if (this.isEditMode()) {
      this.route.navigate([`/cases/case-details/${this.caseId()}`]);
    } else {
      this.route.navigate(['/cases']);
    }
  }

  cancel() {
    this.route.navigate(['/cases']);
  }
}
