import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response';
import {
  ClientProfile,
  UpdateClientProfilePayload,
  ChangeClientPasswordPayload
} from '../models/client-profile';

@Injectable({
  providedIn: 'root'
})
export class ClientSettingsService {

  private readonly baseUrl = `${environment.BACK_API_URL}Client`;

  private readonly apiRoot = environment.BACK_API_URL.replace(/\/api\/V1\/?$/i, '');

  constructor(
    private readonly http: HttpClient
  ) {}

  getProfile(id: string): Observable<ApiResponse<ClientProfile>> {
    return this.http.get<ApiResponse<ClientProfile>>(
      `${this.baseUrl}/get-by-id/${id}`
    ).pipe(timeout(10000));
  }

  updateProfile(payload: UpdateClientProfilePayload): Observable<ApiResponse<ClientProfile>> {
    return this.http.put<ApiResponse<ClientProfile>>(
      `${this.baseUrl}/edit`,
      payload
    ).pipe(timeout(10000));
  }

  changePassword(payload: ChangeClientPasswordPayload): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(
      `${this.baseUrl}/change-password`,
      payload
    ).pipe(timeout(10000));
  }

  uploadProfileImage(file: File): Observable<ApiResponse<string>> {
    const formData = new FormData();
    formData.append('Image', file);
    return this.http.post<ApiResponse<string>>(
      `https://localhost:7081/profile/upload-image`,
      formData
    ).pipe(timeout(10000));
  }
}
