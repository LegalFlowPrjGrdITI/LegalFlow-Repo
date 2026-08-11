import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LawyerDetails } from '../../consultations/models/consultation.model';

export interface LawyerFee {
  written: number;
  phone: number;
  meeting: number;
}

export interface LawyerSelectDto {
  id: string;
  name?: string;
  fullName?: string;
  specialty?: string;
  location?: string;
  experienceYears?: number;
  rating?: number;
  reviewsCount?: number;
  isOnline?: boolean;
  avatarUrl?: string;
}
export interface CreateConsultationRequest {
  lawyerId: string;
  type: number;
  description: string;
  preferredDate: string;
  caseId?: string | null;
  fullName: string;
  phone: string;
  email: string;
  address: string;
}
@Injectable({
  providedIn: 'root',
})
export class ConsultationService {
  private http = inject(HttpClient);
  private baseUrl = environment.BACK_API_URL;

  getLawyersList(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Lawyer/GetAll`);
  }
  //   getLawyerFees(lawyerId: string): Observable<LawyerFee> {
  //     return this.http.get<LawyerFee>(`${this.baseUrl}Consultation/fees/${lawyerId}`);
  //   }
  getLawyerFees(lawyerId: string): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Consultation/fees/${lawyerId}`);
  }

  addConsultation(data: CreateConsultationRequest): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}Consultation/add`, data);
  }
  getLawyerById(id: string): Observable<LawyerDetails> {
    return this.http.get<LawyerDetails>(`${this.baseUrl}Lawyer/GetById/${id}`);
  }
}
