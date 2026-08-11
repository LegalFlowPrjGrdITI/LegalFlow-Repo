import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { JwtService } from '../../features/auth/services/Decode.service';
import { TokenStorageService } from '../../features/auth/services/token-storage.service';


export const guestGuard: CanActivateFn = () => {

  const jwtService = inject(JwtService);
  const router = inject(Router);


  if (!jwtService.isLoggedIn()) {
    return true;
  }


  const role = jwtService.getRole();


  if(role === 'Lawyer'){
    return router.createUrlTree(['/lawyer/dashboard']);
  }


  if(role === 'Client'){
    return router.createUrlTree(['/client']);
  }

  if(role === 'Admin'){

  return router.createUrlTree(['/admin/dashboard']);

}


  return router.createUrlTree(['/auth/login']);
};