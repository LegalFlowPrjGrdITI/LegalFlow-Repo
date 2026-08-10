import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';

// Services & Models
import { ConsultationService } from '../../services/consultation.service';
import { Button } from '../../../../shared/ui/button/button';
import { InputComponent } from '../../../../shared/ui/input-component/input-component';

@Component({
  selector: 'app-add-consultation',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Button, InputComponent],
  templateUrl: './add-consultation.html',
  styleUrl: './add-consultation.css',
})
export class AddConsultationComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly consultationService = inject(ConsultationService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly location = inject(Location);

  // Signals لإدارة حالة الواجهة
  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string>('');
  successMessage = signal<string>('');

  lawyerId = signal<string>('');

  // أنواع الاستشارات المطابقة للـ Backend Enum
  consultationTypes = [
    { value: 0, label: 'استشارة كتابية', icon: '📝', description: 'رد كتابي مفصل على جميع استفساراتك القانونية' },
    { value: 1, label: 'استشارة هاتفية', icon: '📞', description: 'مكالمة صوتية مباشرة مع المحامي لمناقشة التفاصيل' },
    { value: 2, label: 'استشارة حضورية', icon: '🏛️', description: 'لقاء مباشر مع المحامي في مكتبه المقر' },
  ];

  consultationForm!: FormGroup;

  ngOnInit(): void {
    // جلب معرف المحامي من الـ Query Params أو الـ Route Params إذا وُجد
    const lawyerIdParam = this.route.snapshot.queryParamMap.get('lawyerId') || this.route.snapshot.paramMap.get('lawyerId') || '';
    this.lawyerId.set(lawyerIdParam);

    this.initForm();
  }

  private initForm(): void {
    this.consultationForm = this.fb.group({
      lawyerId: [this.lawyerId(), [Validators.required]],
      type: [0, [Validators.required]], // 0: Written, 1: Phone, 2: In-Person
      title: ['', [Validators.required, Validators.minLength(5), Validators.maxLength(150)]],
      description: ['', [Validators.required, Validators.minLength(20)]],
      preferredDate: ['', [Validators.required]],
    });
  }

  selectType(typeValue: number): void {
    this.consultationForm.patchValue({ type: typeValue });
  }

  submitConsultation(): void {
    if (this.consultationForm.invalid) {
      this.consultationForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const command = this.consultationForm.value;

    this.consultationService.addConsultation(command).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        if (res.succeeded) {
          this.successMessage.set('تم تقديم طلب الاستشارة بنجاح! جاري تحويلك لقائمة الاستشارات...');
          setTimeout(() => {
            this.router.navigate(['/consultations']);
          }, 2000);
        } else {
          this.errorMessage.set(res.message || 'حدث خطأ أثناء تقديم طلب الاستشارة.');
        }
      },
      error: (err) => {
        this.isSubmitting.set(false);
        const apiError = err.error?.message || 'تعذر الاتصال بالسيرفر، يرجى المحاولة لاحقاً.';
        this.errorMessage.set(apiError);
      },
    });
  }

  goBack(): void {
    this.location.back();
  }
}