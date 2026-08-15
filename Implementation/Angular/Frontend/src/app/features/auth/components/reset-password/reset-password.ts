import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
 
function passwordMatchValidator(
  control: AbstractControl
): ValidationErrors | null {
  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;

  if (!password || !confirmPassword) {
    return null;
  }

  return password === confirmPassword ? null : { passwordMismatch: true };
}

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.css'
})
export class ResetPassword {
  loading = false;
  showPassword = false;
  showConfirmPassword = false;

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly _toast = inject(ToastService);

  resetForm = new FormGroup(
    {
      password: new FormControl('', [
        Validators.required,
        Validators.minLength(6)
      ]),
      confirmPassword: new FormControl('', [Validators.required])
    },
    { validators: passwordMatchValidator }
  );

  get f() {
    return this.resetForm.controls;
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  submit() {
    if (this.resetForm.invalid) {
      this.resetForm.markAllAsTouched();
      return;
    }

    const email = localStorage.getItem('resetEmail');

    if (!email) {
      this._toast.show('حدث خطأ في جلب بيانات الحساب، يرجى إعادة طلب تغيير كلمة المرور', 'error');
      this.router.navigate(['/auth/forgot-password']);
      return;
    }

    const data = {
      Email: email,
      Password: this.resetForm.value.password!,
      ConfirmPassword: this.resetForm.value.confirmPassword!
    };

    this.loading = true;

    this.authService.resetPassword(data).subscribe({
      next: (res) => {
        this.loading = false;
        localStorage.removeItem('resetEmail');
        localStorage.removeItem('token');
        localStorage.removeItem('refreshToken');

        this._toast.show('تم إعادة تعيين كلمة المرور بنجاح، يمكنك تسجيل الدخول الآن', 'success');
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        console.error(err);
        this.loading = false;

        const errorMessage = err.error?.message || err.error || 'حدث خطأ أثناء تغيير كلمة المرور، يرجى المحاولة لاحقاً';
        this._toast.show(errorMessage, 'error');
      }
    });
  }
}