import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { RouterLink } from '@angular/router';

import { passwordMatchValidator } from '../../../../core/validators/password-match.validator';
import { strongPasswordValidator } from '../../../../core/validators/strong-password.validator';
import { egyptianPhoneValidator } from '../../../../core/validators/egyptian-phone.validator';

import { RegisterDto } from '../../models/register.dto';
import { AuthService } from '../../services/auth.service';
import { ExternalLogin } from "../exteral-login/external-login";

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    ExternalLogin
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {

  loading = signal(false);

  private readonly authService = inject(AuthService);

  registerForm = new FormGroup(
    {

      fullName: new FormControl('', Validators.required),

      email: new FormControl('', [
        Validators.required,
        Validators.email
      ]),

      phone: new FormControl('', [
        Validators.required,
        egyptianPhoneValidator
      ]),

      role: new FormControl('', Validators.required),

      password: new FormControl('', [
        Validators.required,
        Validators.minLength(8),
        strongPasswordValidator
      ]),

      confirmPassword: new FormControl('', Validators.required),

      terms: new FormControl(false, Validators.requiredTrue)

    },
    {
      validators: passwordMatchValidator
    }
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

      displayName: this.registerForm.value.fullName ?? '',

      email: this.registerForm.value.email ?? '',

      phoneNumber: this.registerForm.value.phone ?? '',

      role: this.registerForm.value.role ?? '',

      password: this.registerForm.value.password ?? '',

      confirmPassword: this.registerForm.value.confirmPassword ?? '',

      acceptTerms: this.registerForm.value.terms ?? false

    };

    this.authService.register(registerDto).subscribe({

      next: (res) => {

        console.log(res);

        this.loading.set(false);

        alert('Registration successful. Please check your email.');

      },

      error: (err) => {

        console.error(err);

        this.loading.set(false);

        alert(err.error?.message ?? 'Registration failed');

      }

    });

  }

}