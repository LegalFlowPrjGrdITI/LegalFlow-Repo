import { Routes } from '@angular/router';
import { RegisterComponent } from './components/register/register.component';
import { Login } from './components/login/login';
import { EmailConfirmedComponent } from './pages/email-confirmed/email-confirmed.component';
import { guestGuard } from '../../core/guards/guest.guard';
import { ForgotPasswordComponent } from './components/forgot-password/forgot-password.component';
import { VerifyCode } from './components/verify-code/verify-code'; 
import { ResetPassword } from './components/reset-password/reset-password';
import { AuthCallbackComponent } from './components/auth-callback/auth-callback';

export const authRoutes: Routes = [
  {
    path: 'register',
    component: RegisterComponent,
    canActivate: [guestGuard]
  },

  {
    path: 'login',
    component: Login,
    canActivate: [guestGuard]
  },

  {
    path: 'email-confirmed',
    component: EmailConfirmedComponent
  },

  {
    path: 'forgot-password',
    component: ForgotPasswordComponent
  },

  {
    path: 'verify-code',
    component: VerifyCode
  },
  
  {
    path: 'reset-password',
    component: ResetPassword
  },
  { path: 'callback', component: AuthCallbackComponent }
  
];