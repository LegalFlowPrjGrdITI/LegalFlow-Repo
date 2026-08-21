import { Component, inject, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from './../../../../environments/environment';

function passwordMatchValidator(
  control: AbstractControl,
): ValidationErrors | null {
  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;

  if (!password || !confirmPassword) {
    return null;
  }

  return password === confirmPassword ? null : { passwordMismatch: true };
}

@Component({
  selector: 'app-confirm-invitation',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './confirm-invitation.html',
  styleUrl: './confirm-invitation.css',
})
export class ConfirmInvitation implements OnInit {
  loading = false;
  success = false;
  errorMessage = '';
  showPassword = false;
  showConfirmPassword = false;

  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  private encryptedUserId = '';
  private encryptedCode = '';

  form = new FormGroup(
    {
      password: new FormControl('', [
        Validators.required,
        Validators.minLength(6),
      ]),
      confirmPassword: new FormControl('', [Validators.required]),
    },
    { validators: passwordMatchValidator },
  );

  get f() {
    return this.form.controls;
  }

  constructor() {
    this.encryptedUserId = this.route.snapshot.queryParams['userId'] || '';
    this.encryptedCode = this.route.snapshot.queryParams['code'] || '';

    if (!this.encryptedUserId || !this.encryptedCode) {
      this.errorMessage = 'رابط الدعوة غير صالح أو منتهي الصلاحية.';
    }
  }

  ngOnInit(): void {}

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPasswordVisibility(): void {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (!this.encryptedUserId || !this.encryptedCode) {
      this.errorMessage = 'رابط الدعوة غير صالح.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.http
      .post(`${environment.BACK_API_URL}Client/confirm-invite`, {
        encryptedUserId: this.encryptedUserId,
        encryptedToken: this.encryptedCode,
        newPassword: this.form.value.password!,
      })
      .subscribe({
        next: () => {
          this.loading = false;
          this.success = true;
        },
        error: (err) => {
          this.loading = false;
          this.errorMessage =
            err.error?.message ||
            'حدث خطأ أثناء تفعيل الحساب. يرجى المحاولة لاحقاً.';
        },
      });
  }

  goToLogin(): void {
    this.router.navigate(['/auth/login']);
  }
}
