import {
  ApplicationConfig,
  inject,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideRouter } from '@angular/router';

import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';

import { provideMarkdown } from 'ngx-markdown';
import { firstValueFrom } from 'rxjs';
import { authInterceptor } from './core/interceptors/auth-interceptor';
import { errorInterceptor } from './core/interceptors/error.interceptor';
import { loadingInterceptor } from './core/interceptors/loading-interceptor';
import { AuthService } from './features/auth/services/auth.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),

    provideMarkdown(),

    provideRouter(routes),

    provideHttpClient(withInterceptors([authInterceptor, errorInterceptor, loadingInterceptor])),

    provideAppInitializer(() => {
      const auth = inject(AuthService);
      return firstValueFrom(auth.refresh()).catch(() => {});
    }),
  ],
};
