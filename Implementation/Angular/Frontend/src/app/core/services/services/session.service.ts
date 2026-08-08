import { environment } from './../../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AddSessionRequest {
  caseId: string;
  number: string;
  date: string;        // 'YYYY-MM-DD'
  startAt: string;      // ISO datetime
  endAt: string;        // ISO datetime
  notes: string;
  title: string;
  type: number;
  location: string;
  status: number;
}



// AFTER
export enum SessionStatus {
  Scheduled = 1,
  Completed = 2,
  Cancelled = 3,
  Postponed = 4
}

export enum SessionType {
  CourtSession = 1,
  ClientMeeting = 2,
  Consultation = 3,
  FollowUp = 4,
  Other = 5
}

// AFTER
export interface AddSessionResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}



//get session api dto
// ADD to session.service.ts

export interface SessionDto {
  id: string;
  number: string;
  date: string;
  startAt: string;
  endAt: string;
  notes: string;
  title: string;
  type: number;
  location: string | null;
  status: number;
}

export interface SessionListResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: SessionDto[];
}

export interface EditSessionRequest {
  id: string;
  number: string;
  date: string;
  startAt: string;
  endAt: string;
  notes: string;
  title: string;
  type: number;
  location: string;
  status: number;
}

export interface EditSessionResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}

export interface DeleteSessionResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}


@Injectable({
  providedIn: 'root'
})
export class SessionService {

  private http = inject(HttpClient);
  private sessionUrl = `${environment.BACK_API_URL}session`;

  AddSession(payload: AddSessionRequest): Observable<AddSessionResponse> {
    return this.http.post<AddSessionResponse>(
      `${this.sessionUrl}/add`,
      payload
    );
  }

  // ADD inside SessionService
GetSessionsByCaseId(caseId: string): Observable<SessionListResponse> {
  return this.http.get<SessionListResponse>(
    `${this.sessionUrl}/case/${caseId}`
  );
}

EditSession(payload: EditSessionRequest): Observable<EditSessionResponse> {
  return this.http.put<EditSessionResponse>(
    `${this.sessionUrl}/edit`,
    payload
  );
}

DeleteSession(id: string): Observable<DeleteSessionResponse> {
  return this.http.delete<DeleteSessionResponse>(
    `${this.sessionUrl}/delete/${id}`
  );
}

}