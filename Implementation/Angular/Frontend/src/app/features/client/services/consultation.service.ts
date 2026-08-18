import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ConsultationListItem,
  LawyerDetails,
  RawLawyerDetailsResponse,
} from '../../consultations/models/consultation.model';
import { Response } from '../../../core/models/Response/response-result';
import { SpecializationDto } from '../models/specialization-dto';
export interface ApiResponse<T> {
  statusCode: number;
  succeeded: boolean;
  data: T;
  message?: string;
}
export interface LawyerFee {
  written: number;
  phone: number;
  meeting: number;
}
export interface LawyerFeeDto {
  type: number;
  price: number;
  durationMinutes: number;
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
  private specializationsCache: SpecializationDto[] | null = null;

  getLawyersList(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Lawyer/GetAll`);
  }
  //   getLawyerFees(lawyerId: string): Observable<LawyerFee> {
  //     return this.http.get<LawyerFee>(`${this.baseUrl}Consultation/fees/${lawyerId}`);
  //   }
  //   getLawyerFees(lawyerId: string): Observable<any> {
  //     return this.http.get<any>(`${this.baseUrl}Consultation/fees/${lawyerId}`);
  //   }
  getLawyerFees(lawyerId: string): Observable<LawyerFeeDto[]> {
    return this.http
      .get<ApiResponse<LawyerFeeDto[]>>(`${this.baseUrl}Consultation/fees/${lawyerId}`)
      .pipe(map((res) => res.data));
  }
  // addConsultation(data: CreateConsultationRequest): Observable<any> {
  //   return this.http.post<any>(`${this.baseUrl}Consultation/add`, data);
  // }

  addConsultation(formData: FormData): Observable<Response<string>> {
    return this.http.post<Response<string>>(`${this.baseUrl}Consultation/add`, formData);
  }
  // getLawyerById(id: string): Observable<LawyerDetails> {
  //   return this.http.get<LawyerDetails>(`${this.baseUrl}Lawyer/GetById/${id}`);
  // }
  getLawyerById(id: string): Observable<LawyerDetails> {
    return this.http
      .get<RawLawyerDetailsResponse>(`${this.baseUrl}Lawyer/GetById/${id}`)
      .pipe(map((raw) => this.mapLawyerResponse(raw)));
  }
  getMyConsultations(): Observable<Response<ConsultationListItem[]>> {
    return this.http.get<Response<ConsultationListItem[]>>(`${this.baseUrl}Consultation/mine`);
  }
  getConsultationById(id: string): Observable<Response<ConsultationListItem>> {
    return this.http.get<Response<ConsultationListItem>>(`${this.baseUrl}Consultation/${id}`);
  }
  getSpecializations(): Observable<SpecializationDto[]> {
    if (this.specializationsCache) {
      return new Observable((subscriber) => {
        subscriber.next(this.specializationsCache!);
        subscriber.complete();
      });
    }
    return this.http.get<SpecializationDto[]>(`${this.baseUrl}Specialization/GetAll`).pipe(
      map((list) => {
        this.specializationsCache = list;
        return list;
      }),
    );
  }
  private mapLawyerResponse(raw: RawLawyerDetailsResponse): LawyerDetails {
    return {
      id: raw.id,
      name: raw.name,
      officeName: raw.officeName,
      barNumber: raw.barNumber,
      availability: raw.available,
      experienceYears: raw.experienceYears,
      bio: raw.baio,
      government: raw.govern,
      officeAddress: raw.officeAddress,
      officePhone: raw.officePhone,

      qualifications: (raw.qualificationResp ?? [])
        .map((q) => q.name)
        .filter((n): n is string => !!n),
      specializationNames: [],
    };
  }
  getMine(): Observable<Response<ConsultationListItem[]>> {
    return this.http.get<Response<ConsultationListItem[]>>(`${this.baseUrl}/mine`);
  }

  // getMine(): Observable<Response<ConsultationListItem[]>> {
  //   return this.http.get<Response<ConsultationListItem[]>>(`${this.baseUrl}mine`);
  // }
  //     getConsultationById(id: string): Observable<any> {
  //   return this.http.get<any>(`${this.baseUrl}/GetById/${id}`);
  // }
}
