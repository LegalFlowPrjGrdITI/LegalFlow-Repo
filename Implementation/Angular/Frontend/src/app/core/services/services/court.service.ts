import { environment } from './../../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AddCourtRequest {
  caseId: string;
  name: string;
  location: string;
}

export interface AddCourtResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}

export interface CourtDto {
  id: string;
  name: string;
  location: string;
}

export interface CourtResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CourtDto;
}

@Injectable({
  providedIn: 'root'
})
export class CourtService {

  private http = inject(HttpClient);
  private courtUrl = `${environment.BACK_API_URL}court`;

  AddCourt(payload: AddCourtRequest): Observable<AddCourtResponse> {
    return this.http.post<AddCourtResponse>(
      `${this.courtUrl}/add`,
      payload
    );
  }

  GetCourtByCaseId(caseId: string): Observable<CourtResponse> {
    return this.http.get<CourtResponse>(
      `${this.courtUrl}/case/${caseId}`
    );
  }
}