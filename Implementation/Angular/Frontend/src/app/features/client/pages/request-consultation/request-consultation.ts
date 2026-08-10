// import { Component, OnInit, inject, ChangeDetectorRef, signal } from '@angular/core';
// import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

// import { CommonModule } from '@angular/common';
// import { ConsultationService } from '../../services/consultation.service';
// import { LawyerDetails } from '../../../consultations/models/consultation.model';

// @Component({
//   selector: 'app-request-consultation',
//   templateUrl: './request-consultation.html',
//   styleUrls: ['./request-consultation.css'],
//   imports: [
//     CommonModule,
//     ReactiveFormsModule 
//   ],
// })
// export class RequestConsultationComponent implements OnInit {
//   private fb = inject(FormBuilder);
//   private consultationService = inject(ConsultationService);
//   private cdr = inject(ChangeDetectorRef);
//   selectedLawyer = signal<LawyerDetails | null>(null);
// lawyersList: any[] = [];
//   consultationForm!: FormGroup;
//   isSubmitting = false;

//   ngOnInit(): void {
//     this.initForm();
//   this.loadLawyers();
//   this.listenToLawyerSelect();
//   }

//   private initForm(): void {
//     this.consultationForm = this.fb.group({
//       lawyerId: ['', Validators.required],
//       type: [0, Validators.required],
//       description: ['', [Validators.required, Validators.minLength(10)]],
//       preferredDate: [new Date().toISOString(), Validators.required],
//       caseId: [null],
//       fullName: ['', Validators.required],
//       phone: ['', [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)]],
//       email: ['', [Validators.required, Validators.email]],
//       address: ['', Validators.required]
//     });
//   }
// listenToLawyerSelect(): void {
//     this.consultationForm.get('lawyerId')?.valueChanges.subscribe((lawyerId: string) => {
//       if (lawyerId) {
//         this.consultationService.getLawyerById(lawyerId).subscribe({
//           next: (data) => {
//             this.selectedLawyer.set(data);
//           },
//           error: (err) => {
//             console.error('Error fetching lawyer details:', err);
//             this.selectedLawyer.set(null);
//           }
//         });
//       } else {
//         this.selectedLawyer.set(null);
//       }
//     });
//   }
//   onSubmit(): void {
//     if (this.consultationForm.invalid) {
//       this.consultationForm.markAllAsTouched();
//       return;
//     }

//     this.isSubmitting = true;
//     const payload = this.consultationForm.value;

//     this.consultationService.addConsultation(payload).subscribe({
//       next: (response) => {
//         this.isSubmitting = false;
//         console.log('Consultation added successfully:', response);
//         alert('تم إرسال طلب الاستشارة بنجاح!');
//         this.consultationForm.reset();
//         this.cdr.detectChanges();
//       },
//       error: (error) => {
//         this.isSubmitting = false;
//         console.error('Error adding consultation:', error);
//         alert('حدث خطأ أثناء إرسال الاستشارة، برجاء المحاولة لاحقاً.');
//         this.cdr.detectChanges();
//       }
//     });
//   }
//   lawyers: Array<{ id: string; name: string; specialty?: string }> = [];



// loadLawyers(): void {
//   this.consultationService.getLawyersList().subscribe({
//     next: (data) => this.lawyers = data,
//     error: (err) => console.error('Error fetching lawyers', err)
//   });
// }
// }

import { Component, OnInit, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LawyerDetails } from '../../../consultations/models/consultation.model';
import { ConsultationService } from '../../services/consultation.service';
import { CommonModule } from '@angular/common';

export interface ConsultationTypeOption {
  id: number;
  name: string;
  durationMinutes: number;
  price: number;
}

@Component({
  selector: 'app-request-consultation',
   imports: [
    CommonModule,
    ReactiveFormsModule 
  ],
  templateUrl: './request-consultation.html',
  styleUrls: ['./request-consultation.css']
})
export class RequestConsultationComponent implements OnInit {
  consultationForm!: FormGroup;
  lawyersList: any[] = [];

  selectedLawyer = signal<LawyerDetails | null>(null);
  selectedConsultationType = signal<ConsultationTypeOption | null>(null); // 👈 تم إضافتها هنا لتثبيت الخطأ

  consultationTypes: ConsultationTypeOption[] = [
    { id: 1, name: 'استشارة هاتفية', durationMinutes: 30, price: 350 },
    { id: 2, name: 'استشارة أونلاين (فيديو)', durationMinutes: 45, price: 500 },
    { id: 3, name: 'مقابلة في المكتب', durationMinutes: 60, price: 800 },
    { id: 4, name: 'استشارة كتابية/مكتوبة', durationMinutes: 0, price: 200 }
  ];

  constructor(
    private fb: FormBuilder,
    private consultationService: ConsultationService
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadLawyers();
    this.listenToFormChanges();
  }

  initForm(): void {
    this.consultationForm = this.fb.group({
      lawyerId: ['', Validators.required],
      type: ['', Validators.required],
      fullName: ['', Validators.required],
      phone: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      address: ['', Validators.required],
      preferredDate: ['', Validators.required],
      description: ['', Validators.required]
    });
  }

  loadLawyers(): void {
    this.consultationService.getLawyersList().subscribe({
      next: (data) => (this.lawyersList = data),
      error: (err) => console.error('Error fetching lawyers:', err)
    });
  }

  listenToFormChanges(): void {
    this.consultationForm.get('lawyerId')?.valueChanges.subscribe((lawyerId: string) => {
      if (lawyerId) {
        this.consultationService.getLawyerById(lawyerId).subscribe({
          next: (data) => this.selectedLawyer.set(data),
          error: (err) => {
            console.error('Error fetching lawyer details:', err);
            this.selectedLawyer.set(null);
          }
        });
      } else {
        this.selectedLawyer.set(null);
      }
    });

    this.consultationForm.get('type')?.valueChanges.subscribe((typeId) => {
      const selected = this.consultationTypes.find(t => t.id === Number(typeId));
      this.selectedConsultationType.set(selected || null);
    });
  }

  onSubmit(): void {
    if (this.consultationForm.invalid) {
      this.consultationForm.markAllAsTouched();
      return;
    }

    const payload = {
      ...this.consultationForm.value,
      type: Number(this.consultationForm.value.type),
      amount: this.selectedConsultationType()?.price || 0
    };

    this.consultationService.addConsultation(payload).subscribe({
      next: () => alert('تم إرسال طلب الاستشارة بنجاح!'),
      error: (err) => console.error(err)
    });
  }
}