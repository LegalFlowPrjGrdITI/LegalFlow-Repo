import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Button } from '../../../../shared/ui/button/button';

import { ConsultationFee } from '../../models/consultation.model';
import { ConsultationService } from '../../services/consultation.service';
import { InputComponent } from '../../../../shared/ui/input-component/input-component';

@Component({
  selector: 'app-consultation-fees',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, InputComponent, Button],
  templateUrl: './consultation-fees.html',
  styleUrl: './consultation-fees.css',
})
export class ConsultationFees implements OnInit {
  private readonly _fb = inject(FormBuilder);
  private readonly _consultationService = inject(ConsultationService);

  isLoading = signal(true);
  isSaving = signal(false);
  successMessage = signal('');
  errorMessage = signal('');

  // أنواع الاستشارات للـ Display
  typesList = [
    { type: 0, label: 'استشارة مكتوبة' },
    { type: 1, label: 'مكالمة هاتفية' },
    { type: 2, label: 'اجتماع شخصي' },
    { type: 3, label: 'فيديو كول' },
  ];

  form = this._fb.group({
    fees: this._fb.array([]),
  });

  get feesArray(): FormArray {
    return this.form.get('fees') as FormArray;
  }

  ngOnInit(): void {
    this.loadFees();
  }

  loadFees(): void {
    this.isLoading.set(true);
    this._consultationService.getFees().subscribe({
      next: (res) => {
        this.isLoading.set(false);
        if (res.succeeded && res.data) {
          this.populateForm(res.data);
        } else {
          this.initDefaultForm();
        }
      },
      error: () => {
        this.isLoading.set(false);
        this.initDefaultForm();
      },
    });
  }

  private populateForm(existingFees: ConsultationFee[]): void {
    this.feesArray.clear();
    this.typesList.forEach((t) => {
      const found = existingFees.find((f) => f.type === t.type);
      this.feesArray.push(
        this._fb.group({
          type: [t.type],
          price: [found ? found.price : 0, [Validators.required, Validators.min(0)]],
          durationMinutes: [found ? found.durationMinutes : 30, [Validators.required, Validators.min(5)]],
        })
      );
    });
  }

  private initDefaultForm(): void {
    this.feesArray.clear();
    this.typesList.forEach((t) => {
      this.feesArray.push(
        this._fb.group({
          type: [t.type],
          price: [0, [Validators.required, Validators.min(0)]],
          durationMinutes: [30, [Validators.required, Validators.min(5)]],
        })
      );
    });
  }

  getTypeLabel(type: number): string {
    return this.typesList.find((t) => t.type === type)?.label || '';
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.successMessage.set('');
    this.errorMessage.set('');

    const feesData: ConsultationFee[] = this.feesArray.value;

    this._consultationService.setFees(feesData).subscribe({
      next: (res) => {
        this.isSaving.set(false);
        if (res.succeeded) {
          this.successMessage.set('تم حفظ أسعار وإعدادات الاستشارات بنجاح');
        } else {
          this.errorMessage.set(res.message || 'حدث خطأ أثناء الحفظ');
        }
      },
      error: (err) => {
        this.isSaving.set(false);
        this.errorMessage.set(err.error?.message || 'تعذر الإتصال بالسيرفر');
      },
    });
  }
}