import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, Timestamp } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/model';

export interface SettingsApiResponse {
  id: string;
  name: string;
  imageUrl?: string;
  email: string;
  phoneNumber: string;
  officeName?: string;
  barNumber?: string;
  experienceYears?: number;
  baio?: string;
  officePhone?: string;
  govern?: string;
  specialties?: string[];
  officeAddress?: string;
  lawyerWorkingHoursResponse?: {
    dayOfWeek: number;
    startTime: string;
    endTime: string;
    isWorking: boolean;
  }[];
  workingHours?: { dayOfWeek: number; startTime: string; endTime: string; isWorking: boolean }[];

  qualificationResp?: { name: string; location: string }[];
}

export interface UpdateLawyerPayload {
  id: string;
  name: string;
  imageUrl?: string;
  email: string;
  phoneNumber: string;
  barNumber?: string;
  experienceYears: number;
  baio: string;

  officeName?: string;
  officePhone?: string;
  officeAddress?: string;
  govern?: string;

  specialties?: string[];

  workingHours?: { dayOfWeek: number; startTime: string; endTime: string; isWorking: boolean }[];

  qualification?: { name: string; location: string }[];
}

@Injectable({
  providedIn: 'root',
})
export class SettingsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.BACK_API_URL}/lawyer`;

  getProfile(id: string): Observable<SettingsApiResponse> {
    return this.http.get<SettingsApiResponse>(` ${environment.BACK_API_URL}Lawyer/GetById/${id}`);
  }

  updateProfile(id: string, data: UpdateLawyerPayload): Observable<void> {
    return this.http.put<void>(` ${environment.BACK_API_URL}Lawyer/Update/${id}`, data);
  }

  uploadProfileImage(file: File): Observable<ApiResponse<string>> {
    const formData = new FormData();

    formData.append('Image', file);

    return this.http.post<ApiResponse<string>>(
      ` ${environment.BACK_API_URL}User/profile/upload-image`,
      formData,
    );
  }
}
