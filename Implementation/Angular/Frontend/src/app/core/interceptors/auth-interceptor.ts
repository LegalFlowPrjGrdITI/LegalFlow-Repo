// // import { HttpInterceptorFn } from '@angular/common/http';

// // const excludedUrls = ['/auth/login', '/auth/register', '/auth/refresh-token'];

// // export const authInterceptor: HttpInterceptorFn = (req, next) => {
// //   const token = localStorage.getItem('token');

// //   const shouldSkip = excludedUrls.some((url) => req.url.includes(url));

// //   if (!token || shouldSkip) {
// //     return next(req);
// //   }

// //   const authReq = req.clone({
// //     setHeaders: {
// //       Authorization: `Bearer ${token}`,
// //     },
// //   });

// //   return next(authReq);
// // };

import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, catchError, filter, switchMap, take, throwError } from 'rxjs';
import { AuthService } from '../../features/auth/services/auth.service';
import { TokenStorageService } from '../../features/auth/services/token-storage.service';

// let isRefreshing = false;
// const refreshTokenSubject = new BehaviorSubject<string | null>(null);

// export const authInterceptor: HttpInterceptorFn = (req, next) => {
//   const jwtService = inject(JwtService);
//   const authService = inject(AuthService);
//   const router = inject(Router);

//   const accessToken = jwtService.getToken();
//   const authReq = accessToken
//     ? req.clone({ setHeaders: { Authorization: `Bearer ${accessToken}` } })
//     : req;

//   return next(authReq).pipe(
//     catchError((error: HttpErrorResponse) => {
//       // لو الخطأ مش 401 أو الـ request أصلاً بتاع login/refresh، رجّع الخطأ زي ما هو
//       if (
//         error.status !== 401 ||
//         req.url.includes('/login') ||
//         req.url.includes('/refresh-token')
//       ) {
//         return throwError(() => error);
//       }

//       if (!isRefreshing) {
//         isRefreshing = true;
//         refreshTokenSubject.next(null);

//         return authService.refreshToken().pipe(
//           switchMap((res) => {
//             isRefreshing = false;
//             refreshTokenSubject.next(res.data.accessToken);
//             const retryReq = req.clone({
//               setHeaders: { Authorization: `Bearer ${res.data.accessToken}` },
//             });
//             return next(retryReq);
//           }),
//           catchError((refreshError) => {
//             isRefreshing = false;
//             jwtService.clearTokens();
//             router.navigate(['/auth/login']);
//             return throwError(() => refreshError);
//           }),
//         );
//       } else {
//         // لو فيه أكتر من request بيحصله 401 في نفس الوقت، ينتظروا الـ refresh يخلص
//         return refreshTokenSubject.pipe(
//           filter((token) => token !== null),
//           take(1),
//           switchMap((token) => {
//             const retryReq = req.clone({
//               setHeaders: { Authorization: `Bearer ${token}` },
//             });
//             return next(retryReq);
//           }),
//         );
//       }
//     }),
//   );
// };

let isRefreshing = false;
const refreshTokenSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const store = inject(TokenStorageService);
  const auth = inject(AuthService);
  const router = inject(Router);

  const token = store.get();
  const authReq = req.clone({
    withCredentials: true,
    ...(token && { setHeaders: { Authorization: `Bearer ${token}` } }),
  });

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (
        error.status !== 401 ||
        req.url.includes('/login') ||
        req.url.includes('/refresh-token')
      ) {
        return throwError(() => error);
      }

      if (!isRefreshing) {
        isRefreshing = true;
        refreshTokenSubject.next(null);

        return auth.refresh().pipe(
          switchMap((res) => {
            isRefreshing = false;
            refreshTokenSubject.next(res.accessToken);
            const retryReq = req.clone({
              withCredentials: true,
              setHeaders: { Authorization: `Bearer ${res.accessToken}` },
            });
            return next(retryReq);
          }),
          catchError((refreshError) => {
            isRefreshing = false;
            store.clear();
            router.navigate(['/auth/login']);
            return throwError(() => refreshError);
          }),
        );
      } else {
        return refreshTokenSubject.pipe(
          filter((t): t is string => t !== null),
          take(1),
          switchMap((t) => {
            const retryReq = req.clone({
              withCredentials: true,
              setHeaders: { Authorization: `Bearer ${t}` },
            });
            return next(retryReq);
          }),
        );
      }
    }),
  );
};
