import { JwtPayload } from './../../../auth/services/Decode.service';
import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { WizardStep } from '../../models/wizard-step.';

import { UiStepperComponent } from '../../shared/ui-stepper/ui-stepper';
import { BasicInformationComponent } from "./component/basic-information/basic-information";
import { ClientInformationComponent } from './component/execution-document/execution-document';
import { UiWizardFooterComponent } from './component/ui-wizard-footer/ui-wizard-footer';
import { CaseDetailsComponent } from './component/case-details/case-details';
import { DocumentsComponent } from './component/document-case/documents-case';
// ADD
import { firstValueFrom, forkJoin } from 'rxjs';
import { CaseService } from '../../../../core/services/case.service'; // adjust path
import { DocumentService } from '../../../../core/services/document.service'; // adjust path
import { AddDocumentRequest } from '../../../../core/models/Document/AddDocumentResAndReq';
import { ClientService } from '../../../../core/services/client.service';
import { Router } from '@angular/router';
import { ClientResponseData } from '../../../../core/models/Client/AddClientReqAndResp';
// import { CaseDetailComponent } from "../case-details/case-detail.component";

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
    DocumentsComponent
],
  templateUrl: './add-case.html',
  styleUrl: './add-case.css'
})
export class AddCaseComponent {


  private caseService = inject(CaseService);
  private documentService = inject(DocumentService);
  private clientService = inject(ClientService);
  private route=inject(Router);
  isSubmitting = signal(false); 
  errorMessage = signal<string | null>(null);
  caseId = signal<string | null>(null);


selectedExistingClient = signal<ClientResponseData | null>(null);




  private fb = inject(FormBuilder);

  currentStep = signal(0);

  steps: WizardStep[] = [
    {
      title: 'المعلومات الأساسية'
    },
    {
      title:  'معلومات العميل'
    },
    {
      title: 'تفاصيل القضية  '
    },
    {
      title: 'المستندات'
    }
  ];

  // Step 1
  basicInformationForm = this.fb.group({

    number: ['#AUTO'],

    title: ['', Validators.required],

    type: ['', Validators.required],

    status:this.fb.control<number | null>(1, Validators.required) ,

    // status:['', Validators.required] ,

    riskLevel: ['', Validators.required],

    startDate: ['', Validators.required],

    court: [''],

    archiveNumber: [''],

    description: [''],

    notes: ['']

  });

  // Step 2
  executionDocumentForm = this.fb.group({

  clientStatus: ['new', Validators.required],

  fullName: [
    '',
    [
      Validators.required,
      Validators.minLength(3),
      Validators.maxLength(100)
    ]
  ],

  nationalId: [
    '',
    [
      Validators.required,
      Validators.pattern(/^\d{13}$/)
    ]
  ],

  phoneNumber: [
    '',
    [
      Validators.required,
      Validators.pattern(/^01[0125]\d{8}$/)
    ]
  ],

  email: [
    '',
    [
      Validators.email
    ]
  ],

  address: [
    '',
    [
      Validators.maxLength(250)
    ]
  ],

  governorate: [
    '',
    Validators.required
  ],

  birthDate: [
    '',
    Validators.required
  ],

  gender: [
    '',
    Validators.required
  ],

  jobTitle: [
    '',
    Validators.maxLength(100)
  ],

  employer: [
    '',
    Validators.maxLength(100)
  ],

  maritalStatus: [
    '',
    Validators.required
  ],

  notes: [
    '',
    Validators.maxLength(1000)
  ],

  sendWelcomeEmail: [false]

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
  circuitNumber: [''],
  judgeName: [''],
  firstSessionDate: [''],
  firstSessionTime: [''],
  memorandumDate: [''],

  // Lawyer
  responsibleLawyer: ['', Validators.required],
  currentLawyer: [false],

  // Notes
  internalNotes: ['']

});

documentsForm = this.fb.group({

  documents: this.fb.control<File[]>([])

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
  attachmentsForm = this.fb.group({

  });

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

// AFTER
  async next(): Promise<void> {

  console.log(this.caseId())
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
      // this.submitBasicInformation();
      // return; // step advances inside the subscribe callback
      // this.currentStep.update(step => step + 1);

      break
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

    const clientStatus = this.executionDocumentForm.controls.clientStatus.value;


      if (clientStatus === 'existing') {
        if (!this.existingClientId()) {
          this.errorMessage.set('يرجى اختيار عميل موجود');
          return;
        }
      } else if (this.executionDocumentForm.invalid) {
        this.executionDocumentForm.markAllAsTouched();
          
    
      
        return;
      }else if ( await this.isClientExists()) {
       console.log(await this.isClientExists())
        this.executionDocumentForm.controls.nationalId.setErrors({ clientExists: true });
            this.errorMessage.set(
      'هذا العميل موجود بالفعل، يرجى اختياره من العملاء الحاليين.'
      );


      return;
    }



 


  

  // this.submitClientInformation();
  break;


    case 2:
      if (this.caseDetailsForm.invalid) {
        this.caseDetailsForm.markAllAsTouched();
        return;
      }
      // this.submitCaseDetails();
      // this.currentStep.update(step => step + 1);

      // return; // step advances inside the subscribe callback
     break
    // case 3:
    //   this.submitDocuments();
    //   return;
    //   break

    default:
      break;
  }
  console.log("kjkj",this.caseDetailsForm.valid);
console.log(this.caseDetailsForm.errors);
console.log(this.caseDetailsForm.value);

  if (this.currentStep() < this.steps.length - 1 ) {
    this.currentStep.update(step => step + 1);
  }
}







private async isClientExists(): Promise<boolean> {
  
  let term=this.executionDocumentForm.controls.nationalId.value??"";

  try {
    const res = await firstValueFrom(
      this.clientService.SearchClient(term)
    );

    return (res.data?.length ?? 0) > 0;
  } catch (error) {
    console.error('Failed to search client', error);
    return false;
  }
}







  previous(): void {

    if (this.currentStep() > 0) {

      this.currentStep.update(step => step - 1);

    }

  }

  saveDraft(): void {

    

    let value:number|null=0;
    this.basicInformationForm.patchValue({ status: 0 }); // Set status to "Draft"
    
    this.submitBasicInformation();

    this.route.navigate(["/cases"])
  }

  createCase(): void {
     if (this.isSubmitting()) {
     return;
   }

    this.submitBasicInformation()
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
    status:raw.status,
    startDate: raw.startDate!,
    notes: raw.notes ?? '',
    description: raw.description ?? ''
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
  
  this.caseService.AddCase(payload).subscribe({
    next: (res) => {
      // this.isSubmitting.set(false);
      this.caseId.set(res.data.id);
      // this.currentStep.update(step => step + 1);

      if(this.currentStep()>=1){
         this.submitClientInformation();
      }

      if(this.currentStep()>=2){
         this.submitCaseDetails();
      }

      if(this.currentStep()>=3){
         this.submitDocuments();
      }





    },
    error: (err) => {
      this.isSubmitting.set(false);
      this.errorMessage.set('حدث خطأ أثناء حفظ بيانات القضية');
      console.error(err);
    }
  });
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
        this.isSubmitting.set(false);
        this.errorMessage.set('حدث خطأ أثناء ربط العميل بالقضية');
        console.error(err);
      }
    });

  } else if (clientStatus === 'new') {

    const raw = this.executionDocumentForm.getRawValue();

    
    const payload = {
      name: raw.fullName!,
      nationalId: raw.nationalId!,
      phone: raw.phoneNumber!,
      email: raw.email ?? '',
      address: raw.address ?? '',
      city: raw.governorate!,       // TODO: confirm governorate -> city mapping
      dateOfBirth: raw.birthDate!,
      gender: raw.gender!,
      occupation: raw.jobTitle ?? '',
      employer: raw.employer ?? '',
      maritalStatus: raw.maritalStatus!,
      notes: raw.notes ?? '',
      sendInvite: raw.sendWelcomeEmail ?? false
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
          }
        });
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set('حدث خطأ أثناء إنشاء العميل');
        console.error(err);
      }
    });

  } else {
    // TODO: clientStatus === 'both' — behavior still undefined
    this.isSubmitting.set(false);
    this.errorMessage.set('هذا الخيار غير مدعوم حاليًا');
  }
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
      { name: raw.otherParties ?? '', role: 'أطراف أخرى' }
    ]
  };

  const lawyerPayload = {
    caseId,
    lawyerId: raw.responsibleLawyer!,
    notes: raw.internalNotes ?? ''
  };

  this.isSubmitting.set(true);

  forkJoin([
    this.caseService.AddCaseParty(partyPayload),
    this.caseService.AssignLawyer(lawyerPayload)
  ]).subscribe({
    next: () => {
      this.isSubmitting.set(false);
      // this.currentStep.update(step => step + 1);
    },
    error: (err) => {
      this.isSubmitting.set(false);
      this.errorMessage.set('حدث خطأ أثناء حفظ تفاصيل القضية');
      console.error(err);
    }
  });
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
    console.log("there is problem the file don't have data");
    this.finishWizard();
    return;
  }

  this.isSubmitting.set(true);


   


  let payload :AddDocumentRequest = {
    categoryId: "",
    caseId: caseId,
    
    sessionId: undefined,
    consultationId: undefined,
    file: files[0],
  }
  


  const uploads = files.map(file => {
   payload= {
    categoryId: "",
    caseId: caseId,
    
    sessionId: undefined,
    consultationId: undefined,
    file: file,
  }
  // payload.file = ;
// UploadDocument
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
    }
  });
}

private finishWizard(): void {
  console.log('Case creation complete', this.caseId());
  this.route.navigate(['/cases']);
  
}

 cancel(){
    this.route.navigate(['/cases']);

}

}