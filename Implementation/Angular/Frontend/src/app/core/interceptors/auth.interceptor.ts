// export const authInterceptor = () => null;

import { Injectable } from '@angular/core';

import {
  HttpInterceptorFn
} from '@angular/common/http';

import { inject } from '@angular/core';

// import { TokenService }
// from '../services/token.service';


// @Injectable({
//   providedIn: 'root',
// })
// export class AuthInterceptor {}



export const authInterceptor:
HttpInterceptorFn = (req,next) => {



//   const tokenService =
//     inject(TokenService);

//   const token =
//     tokenService.getToken();

//   if (!token) {
//     return next(req);
//   }
let token = localStorage.getItem("token");

  const authRequest =
    req.clone({

      setHeaders: {

        Authorization:
          `Bearer ${token}`
        }

    }
  
  );

  return next(authRequest);

};













