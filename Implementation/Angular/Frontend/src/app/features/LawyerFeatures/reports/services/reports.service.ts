import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { EmbedConfigResponse } from '../models/embed-config.model';

@Injectable({
  providedIn: 'root',
})
export class ReportsService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.BACK_API_URL}Report`;

  getEmbedConfig(): Observable<EmbedConfigResponse> {
    return this.http.get<EmbedConfigResponse>(`${this.baseUrl}/embed-config`);
  }
}
