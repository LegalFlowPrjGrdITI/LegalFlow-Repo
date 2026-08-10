import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { JwtService } from '../../services/Decode.service';
import { ExternalLogin } from '../exteral-login/external-login';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, ExternalLogin],
  templateUrl: './login.html',
  styleUrls: ['./login.css'],
})
export class Login {
  private readonly jwtService = inject(JwtService);

  errorMessage = '';
  loading = signal<boolean>(false);

  loginForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private decode: JwtService,
    private router: Router,
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
    });
  }

  login() {
    if (this.loginForm.invalid) {
      return;
    }

    this.loading.set(true);
    this.errorMessage = '';

    this.auth.login(this.loginForm.value).subscribe({
      next: (res) => {
        // this.jwtService.saveTokens(res.data.accessToken, res.data.refreshToken.tokenString);

        console.log('Res : ', res);
        const role = this.jwtService.getRole();

        console.log("USER ROLE:", role);

        switch (role) {
          case 'Lawyer':
            this.router.navigate(['/lawyer/dashboard']);
            break;

          case 'Client':
            this.router.navigate(['/client/dashboard-client']);
            break;

          case 'Admin':
            this.router.navigate(['/admin']);
            break;

          default:
            this.router.navigate(['/admin/dashboard']);
            break;
        }
        this.loading.set(false);
      },

      error: (err) => {
        this.loading.set(false);
        console.log('err : ', err);

        if (err.error?.message) {
          this.errorMessage = 'البريد الإلكتروني أو كلمة المرور غير صحيحة';
        } else {
          this.errorMessage = 'حدث خطأ أثناء تسجيل الدخول';
        }
      },
      complete: () => {
        this.loading.set(false);
      },
    });
  }
}
