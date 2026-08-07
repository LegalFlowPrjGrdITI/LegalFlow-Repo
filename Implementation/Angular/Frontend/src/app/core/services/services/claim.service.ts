import { environment } from './../../../environments/environment';
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ClaimDto {
  id: string;
  subject: string;
  facts: string;
  requests: string;
  amount: number;
}

export interface ClaimResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: ClaimDto;
}

export interface AddClaimRequest {
  caseId: string;
  subject: string;
  facts: string;
  requests: string;
  amount: number;
}

export interface AddClaimResponse {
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
export class ClaimService {

  private http = inject(HttpClient);
  private claimUrl = `${environment.BACK_API_URL}claim`;

  GetClaimByCaseId(caseId: string): Observable<ClaimResponse> {
    return this.http.get<ClaimResponse>(
      `${this.claimUrl}/case/${caseId}`
    );
  }

  AddClaim(payload: AddClaimRequest): Observable<AddClaimResponse> {
    return this.http.post<AddClaimResponse>(
      `${this.claimUrl}/add`,
      payload
    );
  }
}