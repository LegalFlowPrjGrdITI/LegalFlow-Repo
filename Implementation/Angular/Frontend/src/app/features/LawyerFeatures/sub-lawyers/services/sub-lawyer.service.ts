import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  SubLawyerListResponse,
  SubLawyerCreateResponse,
  SubLawyerActionResponse,
  SubLawyerPayload,
  UserStatus,
} from '../models/sub-lawyer.model';

@Injectable({
  providedIn: 'root',
})
export class SubLawyerService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.BACK_API_URL}SubLawyer`;

  getAll(
    pageNumber: number = 1,
    pageSize: number = 10,
    search?: string,
    status?: UserStatus | null,
    availability?: boolean | null,
  ): Observable<SubLawyerListResponse> {
    let params = new HttpParams()
      .set('PageNumber', pageNumber)
      .set('PageSize', pageSize);

    if (search?.trim()) {
      params = params.set('Search', search.trim());
    }

    if (status !== null && status !== undefined) {
      params = params.set('Status', status);
    }

    if (availability !== null && availability !== undefined) {
      params = params.set('Availability', availability);
    }

    return this.http.get<SubLawyerListResponse>(`${this.baseUrl}/get-all`, {
      params,
    });
  }

  add(payload: SubLawyerPayload): Observable<SubLawyerCreateResponse> {
    return this.http.post<SubLawyerCreateResponse>(`${this.baseUrl}/add`, payload);
  }

  edit(id: string, payload: SubLawyerPayload): Observable<SubLawyerActionResponse> {
    return this.http.put<SubLawyerActionResponse>(`${this.baseUrl}/edit/${id}`, payload);
  }

  delete(id: string): Observable<SubLawyerActionResponse> {
    return this.http.delete<SubLawyerActionResponse>(`${this.baseUrl}/delete/${id}`);
  }

  changeStatus(userId: string, status: UserStatus): Observable<SubLawyerActionResponse> {
    const params = new HttpParams()
      .set('UserId', userId)
      .set('Status', status.toString());

    return this.http.put<SubLawyerActionResponse>(
      `${environment.BACK_API_URL}Lawyer/ChangeStatus`,
      null,
      { params },
    );
  }
}
