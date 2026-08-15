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
  selector: 'app-forgot-password',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css'
})
export class ForgotPasswordComponent {

  loading = false;

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly _toast = inject(ToastService);

  forgotForm = new FormGroup({
    email: new FormControl('', [
      Validators.required,
      Validators.email
    ])
  });

  get f() {
    return this.forgotForm.controls;
  }

  submit() {
    if (this.forgotForm.invalid) {
      this.forgotForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    const email = this.forgotForm.value.email!;

    this.authService.sendResetPasswordCode(email).subscribe({
      next: (res) => {
        console.log(res);
        localStorage.setItem('resetEmail', email);
        this.loading = false;

        this._toast.show('تم إرسال كود التحقق إلى بريدك الإلكتروني بنجاح', 'success');
        this.router.navigate(['/auth/verify-code']);
      },
      error: (err) => {
        console.error(err);
        this.loading = false;

        const errorMessage = err.error?.message || err.error || 'حدث خطأ أثناء إرسال الكود، يرجى المحاولة مرة أخرى';
        this._toast.show(errorMessage, 'error');
      }
    });
  }
}