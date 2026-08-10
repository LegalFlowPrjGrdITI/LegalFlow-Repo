import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { ConsultationService } from '../../services/consultation.service';
import { InputComponent } from '../../../../shared/ui/input-component/input-component';
import { AddConsultationRequest, ConsultationFee, ConsultationType } from '../../models/consultation.model';
import { AuthService } from '../../../auth/services/auth.service';

@Component({
  selector: 'app-request-consultation',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, InputComponent, Button],
  templateUrl: './request-consultation.html',
  styleUrl: './request-consultation.css',
})
export class RequestConsultation implements OnInit {
  private readonly _fb = inject(FormBuilder);
  private readonly _consultationService: ConsultationService = inject(ConsultationService);
  private readonly _router = inject(Router);
private readonly _authService = inject(AuthService);
  isLoadingFees = signal(true);
  isSubmitting = signal(false);
  isSuccess = signal(false);

  availableFees = signal<ConsultationFee[]>([]);
  selectedType = signal<ConsultationType | null>(null);

  form = this._fb.group({
    lawyerId: ['', Validators.required],
    type: [null as ConsultationType | null, Validators.required],
    description: ['', [Validators.required, Validators.minLength(10)]],
    preferredDate: ['', Validators.required],
    preferredTime: [''],
    caseId: [''],
    fullName: ['', Validators.required],
    phone: ['', Validators.required],
    email: [''],
    address: [''],
  });

  typeMeta = [
    { type: ConsultationType.Written, label: 'استشارة مكتوبة', icon: '', desc: 'رد كتابي مفصل خلال 24 ساعة' },
    { type: ConsultationType.Call, label: 'مكالمة هاتفية', icon: '', desc: 'محادثة صوتية مباشرة' },
    { type: ConsultationType.Meeting, label: 'اجتماع شخصي', icon: '', desc: 'لقاء بمقر المكتب' },
    { type: ConsultationType.Video, label: 'فيديو كول', icon: '', desc: 'اجتماع مرئي أونلاين' },
  ];

  ngOnInit(): void {
    // const currentLawyerId = this._authService.getUserId(); 
    this._consultationService.getFees().subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.availableFees.set(res.data);
        }
        this.isLoadingFees.set(false);
      },
      error: () => this.isLoadingFees.set(false),
    });
  }

  selectType(type: ConsultationType): void {
    this.selectedType.set(type);
    this.form.patchValue({ type });
  }

  getPriceForType(type: ConsultationType): number {
    const found = this.availableFees().find((f) => f.type === type);
    return found ? found.price : 0;
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);

    const requestData = this.form.value as AddConsultationRequest;

    this._consultationService.add(requestData).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        if (res.succeeded) {
          this.isSuccess.set(true);
        }
      },
      error: () => this.isSubmitting.set(false),
    });
  }

  goToMyConsultations(): void {
    this._router.navigate(['/client/consultations']);
  }
}