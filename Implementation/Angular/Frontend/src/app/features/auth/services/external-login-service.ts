import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ExternalLoginService {
  http = inject(HttpClient);
  baseUrl = environment.BACK_API_URL + 'ExternalLogin';

  login(provider: string) {
    window.location.href =
      `${this.baseUrl}/external-login?provider=${provider}`;
  }

}
