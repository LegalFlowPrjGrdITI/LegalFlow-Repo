import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult, Response } from '../../../core/models/Response/response-result';
import { environment } from '../../../environments/environment';
import {
  AddConsultationRequest,
  ConsultationFee,
  ConsultationListItem,
  RespondToConsultationRequest,
  UpdateConsultationStatusRequest,
} from '../models/consultation.model';

@Injectable({ providedIn: 'root' })
export class ConsultationService {
  private baseUrl = environment.BACK_API_URL + 'Consultation';
  private readonly _http = inject(HttpClient);

  add(request: AddConsultationRequest): Observable<Response<string>> {
    return this._http.post<Response<string>>(`${this.baseUrl}/add`, request);
  }

  respond(request: RespondToConsultationRequest): Observable<Response<string>> {
    return this._http.post<Response<string>>(`${this.baseUrl}/respond`, request);
  }

  getMine(
    pageNumber: number = 1,
    pageSize: number = 10,
  ): Observable<PagedResult<ConsultationListItem>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this._http.get<PagedResult<ConsultationListItem>>(`${this.baseUrl}/mine`, { params });
  }

  getById(id: string): Observable<Response<ConsultationListItem>> {
    return this._http.get<Response<ConsultationListItem>>(`${this.baseUrl}/${id}`);
  }

  setFees(fees: ConsultationFee[]): Observable<Response<string>> {
    return this._http.post<Response<string>>(`${this.baseUrl}/add-fee`, { fees });
  }
  // getFees(lawyerId: string): Observable<Response<ConsultationFee[]>> {
  //   return this._http.get<Response<ConsultationFee[]>>(`${this.baseUrl}/fees/${lawyerId}`);
  // }
  // getLawyerFees(lawyerId: string): Observable<Response<ConsultationFee[]>> {
  //   return this._http.get<Response<ConsultationFee[]>>(`${this.baseUrl}/fees/${lawyerId}`);
  // }
  getLawyerFees(lawyerId: string): Observable<any> {
    return this._http.get<any>(`${this.baseUrl}Consultation/fees/${lawyerId}`);
  }
  getFees(): Observable<Response<ConsultationFee[]>> {
    return this._http.get<Response<ConsultationFee[]>>(`${this.baseUrl}/my-fees`);
  }
  addConsultation(command: any): Observable<Response<any>> {
    return this._http.post<Response<any>>(`${this.baseUrl}`, command);
  }

  updateStatus(request: UpdateConsultationStatusRequest): Observable<Response<string>> {
    return this._http.post<Response<string>>(`${this.baseUrl}/update-status`, request);
  }
}
