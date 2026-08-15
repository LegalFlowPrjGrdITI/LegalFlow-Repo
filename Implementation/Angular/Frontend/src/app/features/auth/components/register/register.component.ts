import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideArrowLeft,
  lucideArrowRight,
  lucideBriefcase,
  lucideCheckCircle2,
  lucideLoader2,
  lucideLock,
  lucideMail,
  lucidePhone,
  lucideUser,
  lucideUserCheck,
  lucideUserPlus,
} from '@ng-icons/lucide';

import { egyptianPhoneValidator } from '../../../../core/validators/egyptian-phone.validator';
import { passwordMatchValidator } from '../../../../core/validators/password-match.validator';
import { strongPasswordValidator } from '../../../../core/validators/strong-password.validator';

import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { RegisterDto } from '../../models/register.dto';
import { AuthService } from '../../services/auth.service';
import { ExternalLogin } from '../exteral-login/external-login';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, ExternalLogin, NgIcon],
  providers: [
    provideIcons({
      lucideUserCheck,
      lucideCheckCircle2,
      lucideUser,
      lucideMail,
      lucidePhone,
      lucideLock,
      lucideBriefcase,
      lucideLoader2,
      lucideUserPlus,
      lucideArrowRight,
      lucideArrowLeft,
    }),
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  currentStep = signal<number>(1);
  loading = signal(false);

  private readonly authService = inject(AuthService);
  private readonly _toast = inject(ToastService);

  registerForm = new FormGroup(
    {
      fullName: new FormControl('', Validators.required),
      email: new FormControl('', [Validators.required, Validators.email]),
      phone: new FormControl('', [Validators.required, egyptianPhoneValidator]),
      role: new FormControl('', Validators.required),
      password: new FormControl('', [
        Validators.required,
        Validators.minLength(8),
        strongPasswordValidator,
      ]),
      confirmPassword: new FormControl('', Validators.required),
      terms: new FormControl(false, Validators.requiredTrue),
    },
    {
      validators: passwordMatchValidator,
    },
  );

  get f() {
    return this.registerForm.controls;
  }

  isStep1Valid(): boolean {
    return this.f.fullName.valid && this.f.email.valid && this.f.phone.valid && this.f.role.valid;
  }

  nextStep(): void {
    if (this.isStep1Valid()) {
      this.currentStep.set(2);
    } else {
      this.f.fullName.markAsTouched();
      this.f.email.markAsTouched();
      this.f.phone.markAsTouched();
      this.f.role.markAsTouched();
    }
  }

  prevStep(): void {
    this.currentStep.set(1);
  }

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);

    const registerDto: RegisterDto = {
      displayName: this.registerForm.value.fullName ?? '',
      email: this.registerForm.value.email ?? '',
      phoneNumber: this.registerForm.value.phone ?? '',
      role: this.registerForm.value.role ?? '',
      password: this.registerForm.value.password ?? '',
      confirmPassword: this.registerForm.value.confirmPassword ?? '',
      acceptTerms: this.registerForm.value.terms ?? false,
    };

    this.authService.register(registerDto).subscribe({
      next: (res) => {
        this.loading.set(false);
        this._toast.show('تم إنشاء حسابك بنجاح، برجاء تأكيد بريدك الإلكتروني', 'success');
      },
      error: (err) => {
        console.error(err);
        this.loading.set(false);

        const errorMessage =
          err.error?.message || err.error || 'حدث خطأ أثناء إنشاء الحساب، يرجى المحاولة مرة أخرى';
        this._toast.show(errorMessage, 'error');
      },
    });
  }
}
