import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { egyptianPhoneValidator } from '../../../../core/validators/egyptian-phone.validator';
import { passwordMatchValidator } from '../../../../core/validators/password-match.validator';
import { strongPasswordValidator } from '../../../../core/validators/strong-password.validator';
import { RegisterDto } from '../../models/register.dto';
import { ExternalLogin } from '../exteral-login/external-login';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, ExternalLogin],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  loading = signal(false);
  private authService = inject(AuthService);
  private router = inject(Router);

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

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();

      return;
    }

    this.loading.set(true);

    const registerDto: RegisterDto = {
      fullName: this.registerForm.value.fullName ?? '',

      email: this.registerForm.value.email ?? '',

      phone: this.registerForm.value.phone ?? '',

      role: this.registerForm.value.role ?? '',

      password: this.registerForm.value.password ?? '',

      confirmPassword: this.registerForm.value.confirmPassword ?? '',
    };

    this.authService.register(registerDto).subscribe({
      next: (res) => {

        console.log(res);

        this.loading.set(false);

        this.router.navigate(['/auth/confirm-email']);
      },

      error: (err) => {

        console.error(err);

        this.loading.set(false);
      }
    });
  }
}
