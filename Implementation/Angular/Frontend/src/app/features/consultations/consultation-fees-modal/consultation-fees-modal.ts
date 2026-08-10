import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, output, signal } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Button } from '../../../shared/ui/button/button';
import { InputComponent } from '../../../shared/ui/input-component/input-component';
import { ConsultationService } from '../services/consultation.service';
import { AuthService } from '../../auth/services/auth.service';

@Component({
  selector: 'app-consultation-fees-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Button, InputComponent],
  templateUrl: './consultation-fees-modal.html',
  styleUrl: './consultation-fees-modal.css',
})
export class ConsultationFeesModal implements OnInit {
  private readonly _consultationService = inject(ConsultationService);
  private readonly _authService = inject(AuthService);
  private readonly _fb = inject(FormBuilder);

  closed = output<void>();
  saved = output<void>();

  isLoadingFees = signal<boolean>(true);
  isSavingFees = signal<boolean>(false);
  feesSuccessMessage = signal<string>('');
  feesErrorMessage = signal<string>('');

  feesForm!: FormGroup;

  ngOnInit(): void {
    this.initFeesForm();
    this.fetchFees();
  }

  private initFeesForm(): void {
    this.feesForm = this._fb.group({
      fees: this._fb.array([]),
    });
  }

  get feesArray(): FormArray {
    return this.feesForm.get('fees') as FormArray;
  }

  fetchFees(): void {
    this.isLoadingFees.set(true);
    this.feesErrorMessage.set('');

    // const lawyerId = this._authService.getUserId();

    // if (!lawyerId) {
    //   this.isLoadingFees.set(false);
    //   this.feesErrorMessage.set('تعذر الحصول على معرف المستخدم، يرجى إعادة تسجيل الدخول.');
    //   this.initDefaultFeesForm();
    //   return;
    // }

    this._consultationService.getFees().subscribe({
      next: (res) => {
        this.isLoadingFees.set(false);
        if (res.succeeded && res.data && res.data.length > 0) {
          this.populateFeesForm(res.data);
        } else {
          this.initDefaultFeesForm();
        }
      },
      error: (err) => {
        this.isLoadingFees.set(false);
        const apiError = err.error?.message || 'لم يتم العثور على إعدادات سابقة، يمكنك إضافة الأسعار الآن.';
        this.feesErrorMessage.set(apiError);
        this.initDefaultFeesForm();
      },
    });
  }

  private populateFeesForm(feesData: any[]): void {
    this.feesArray.clear();
    feesData.forEach((fee) => {
      this.feesArray.push(
        this._fb.group({
          type: [fee.type],
          price: [fee.price, [Validators.required, Validators.min(0)]],
          durationMinutes: [fee.durationMinutes, [Validators.required, Validators.min(1)]],
        })
      );
    });
  }

  private initDefaultFeesForm(): void {
    this.feesArray.clear();
    const defaultTypes = [0, 1, 2];
    defaultTypes.forEach((type) => {
      this.feesArray.push(
        this._fb.group({
          type: [type],
          price: [100, [Validators.required, Validators.min(0)]],
          durationMinutes: [30, [Validators.required, Validators.min(1)]],
        })
      );
    });
  }

  saveFees(): void {
    if (this.feesForm.invalid) {
      this.feesForm.markAllAsTouched();
      return;
    }

    this.isSavingFees.set(true);
    this.feesErrorMessage.set('');
    this.feesSuccessMessage.set('');

    this._consultationService.setFees(this.feesForm.value.fees).subscribe({
      next: (res) => {
        this.isSavingFees.set(false);
        if (res.succeeded) {
          this.feesSuccessMessage.set('تم حفظ الأسعار بنجاح.');
          this.saved.emit();
          setTimeout(() => this.close(), 1200);
        } else {
          this.feesErrorMessage.set(res.message || 'حدث خطأ أثناء الحفظ.');
        }
      },
      error: () => {
        this.isSavingFees.set(false);
        this.feesErrorMessage.set('فشل الاتصال بالسيرفر أثناء حفظ البيانات.');
      },
    });
  }

  getTypeMeta(type: number): { label: string; icon: string } {
    switch (type) {
      case 0: return { label: 'استشارة كتابية', icon: '📝' };
      case 1: return { label: 'استشارة هاتفية', icon: '📞' };
      case 2: return { label: 'استشارة حضورية', icon: '🏛️' };
      default: return { label: 'استشارة العامة', icon: '💬' };
    }
  }

  close(): void {
    this.closed.emit();
  }

  onBackdropClick(): void {
    this.close();
  }

  onDialogClick(event: MouseEvent): void {
    event.stopPropagation();
  }
}