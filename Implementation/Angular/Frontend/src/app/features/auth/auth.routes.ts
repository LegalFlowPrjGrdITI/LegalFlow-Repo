import { Routes } from '@angular/router';
import { RegisterComponent } from './components/register/register.component';
import { Login } from './components/login/login';
export const authRoutes = [
    {
    path: 'register',
    component: RegisterComponent
    },

    {
    path: 'login',
    component: Login
    }
];
