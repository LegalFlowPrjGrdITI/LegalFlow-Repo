import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';
import { SKIP_SPINNER } from '../Context/skip-spinner';
import { LoadingService } from '../services/loading-service';

export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  const loadingService = inject(LoadingService);

  if (req.context.get(SKIP_SPINNER)) {
    return next(req);
  }
  loadingService.show();

  return next(req).pipe(finalize(() => loadingService.hide()));
};
