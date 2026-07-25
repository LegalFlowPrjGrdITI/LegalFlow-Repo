import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SettingsApiResponse {
  id: string;
  name: string;
  email: string;
  phoneNumber: string;
  officeName?: string;
  barNumber?: string;
  experienceYears?: number;
  baio?: string;
}

export interface UpdateLawyerPayload {
  id: string;
  name: string;
  email: string;
  phoneNumber: string;
  officeName?: string;
  barNumber?: string;
  experienceYears: number;
  baio: string;
}

@Injectable({
  providedIn: 'root'
})
export class SettingsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.BACK_API_URL}/lawyer`;

  getProfile(id: string): Observable<SettingsApiResponse> {
    return this.http.get<SettingsApiResponse>(`https://localhost:7081/api/V1/Lawyer/GetById/${id}`);
  }

  updateProfile(id: string, data: UpdateLawyerPayload): Observable<void> {
    return this.http.put<void>(`https://localhost:7081/api/V1/Lawyer/Update/${id}`, data);
  }
}
