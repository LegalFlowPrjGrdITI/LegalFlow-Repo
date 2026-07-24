import { HttpInterceptorFn } from '@angular/common/http';

const excludedUrls = ['/auth/login', '/auth/register', '/auth/refresh-token'];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('token');

  const shouldSkip = excludedUrls.some((url) => req.url.includes(url));

  if (!token || shouldSkip) {
    return next(req);
  }

  const authReq = req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });

  return next(authReq);
};
