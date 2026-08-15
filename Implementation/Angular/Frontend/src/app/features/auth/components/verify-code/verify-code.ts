import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ToastService } from '../../../../shared/ui/toast/toast.service';

@Component({
  selector: 'app-verify-code',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './verify-code.html',
  styleUrl: './verify-code.css'
})
export class VerifyCode {

  loading = false;

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly _toast = inject(ToastService);

  verifyForm = new FormGroup({
    code: new FormControl('', [
      Validators.required,
      Validators.minLength(6),
      Validators.maxLength(6)
    ])
  });

  get f() {
    return this.verifyForm.controls;
  }

  submit() {
    if (this.verifyForm.invalid) {
      this.verifyForm.markAllAsTouched();
      return;
    }

    const email = localStorage.getItem('resetEmail');

    if (!email) {
      this._toast.show('حدث خطأ في جلسة التحقق، يرجى إعادة طلب رمز جديد', 'error');
      this.router.navigate(['/auth/forgot-password']);
      return;
    }

    const code = this.verifyForm.value.code!;
    this.loading = true;

    this.authService.confirmResetPasswordCode(email, code).subscribe({
      next: (res) => {
        console.log(res);
        this.loading = false;
        
        this._toast.show('تم التأكد من رمز التحقق بنجاح', 'success');
        this.router.navigate(['/auth/reset-password']);
      },
      error: (err) => {
        console.error(err);
        this.loading = false;

        const errorMessage = err.error?.message || err.error || 'رمز التحقق غير صحيح، يرجى التأكد والمحاولة مجدداً';
        this._toast.show(errorMessage, 'error');
      }
    });
  }
}