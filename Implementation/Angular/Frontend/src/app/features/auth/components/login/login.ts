import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { JwtService } from '../../services/Decode.service';
import { ExternalLogin } from '../exteral-login/external-login';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { 
  lucideScale, 
  lucideCheckCircle2, 
  lucideArrowLeft, 
  lucideMail, 
  lucideLock,
  lucideLoader2
} from '@ng-icons/lucide';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule,NgIcon ,RouterLink, ExternalLogin],
  providers: [
    provideIcons({
      lucideScale,
      lucideCheckCircle2,
      lucideArrowLeft,
      lucideMail,
      lucideLock,
      lucideLoader2
    })
  ],templateUrl: './login.html',
  styleUrls: ['./login.css'],
})
export class Login {
  private readonly jwtService = inject(JwtService);
  private readonly _toast = inject(ToastService);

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

       const role = this.jwtService.getRole();

       this._toast.show("تم تسجيل دخولك  بنجاح",'success')
   
        switch (role) {
          case 'Lawyer':
            this.router.navigate(['/lawyer/dashboard']);
            break;

          case 'Client':
            this.router.navigate(['/client']);
            break;

          case 'TempClient':
            this.router.navigate(['/client']);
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
        this._toast.show( 'فشل في تسجيل الدخول','error')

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
