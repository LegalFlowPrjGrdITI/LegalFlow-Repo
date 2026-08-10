import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {

const router = inject(Router);

return next(req).pipe(

catchError((error: HttpErrorResponse) => {


  if(
    error.status === 401 &&
    !req.url.includes('/refresh-token')
  ){

    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');

    router.navigate(['/auth/login']);

  }


  return throwError(() => error);

})

);

};