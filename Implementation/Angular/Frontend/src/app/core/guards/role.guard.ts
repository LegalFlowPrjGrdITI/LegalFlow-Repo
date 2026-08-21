import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { JwtService } from '../../features/auth/services/Decode.service';

export const roleGuard: CanActivateFn = (route, state) => {

  const jwtService = inject(JwtService);
  const router = inject(Router);

  const allowedRoles = route.data?.['roles'] as string[];

  const userRole = jwtService.getRole();

console.log('Current User Role from Token:', userRole);
  console.log('Allowed Roles for Route:', allowedRoles);
  if (!userRole) {
    return router.createUrlTree(['/auth/login']);
  }


  if (allowedRoles && allowedRoles.includes(userRole)) {
    return true;
  }


  switch(userRole){

    case 'Lawyer':
      return router.createUrlTree(['lawyer/dashboard']);


    case 'Client':
      return router.createUrlTree(['/client']);

    case 'TempClient':
      return router.createUrlTree(['/client']);

    case 'Admin':
      return router.createUrlTree(['/admin/dashboard']);


    default:
      return router.createUrlTree(['/auth/login']);
  }

};