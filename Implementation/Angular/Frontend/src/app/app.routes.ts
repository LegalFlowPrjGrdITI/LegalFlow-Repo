import { Routes } from '@angular/router';
import { authRoutes } from './features/auth/auth.routes';
import { Login } from './features/login/component/login';


export const routes: Routes = [
    {
    path: 'auth',
    children: authRoutes
    },
    {
      path:'login',
      component: Login
    }
];
