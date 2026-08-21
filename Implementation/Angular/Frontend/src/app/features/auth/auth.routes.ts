import { Routes } from '@angular/router';
import { RegisterComponent } from './components/register/register.component';
import { Login } from './components/login/login';
import { EmailConfirmedComponent } from './pages/email-confirmed/email-confirmed.component';
import { ConfirmInvitation } from './pages/confirm-invitation/confirm-invitation';
import { guestGuard } from '../../core/guards/guest.guard';
import { ForgotPasswordComponent } from './components/forgot-password/forgot-password.component';
import { VerifyCode } from './components/verify-code/verify-code'; 
import { ResetPassword } from './components/reset-password/reset-password';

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
    path: 'confirm-invitation',
    component: ConfirmInvitation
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
  }

];