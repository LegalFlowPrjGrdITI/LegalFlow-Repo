import { CasesDashboardComponent } from './../../features/cases/cases/Components/CaseDashboard/cases-dashboard.component';
import { Injectable, inject } from '@angular/core';

import { HttpClient, HttpParams } from '@angular/common/http';

import { Observable } from 'rxjs';

// import { environment } from '../environments/environment';
import { environment } from '../../environments/environment';
import { DashboardResponse } from '../models/Case/DashboardResp';
import { AddCaseRequest, AddCaseResponse } from '../models/Case/AddCaseReqAndRespone';
import{ AddCasePartyRequest, AddCasePartyResponse, CasePartyListResponse } from '../models/Case/AddCasePartyResAndReq';
import{ AssignLawyerRequest, AssignLawyerResponse } from '../models/Case/AssignLawyerResAndReq';
import{ AssignClientRequest, AssignClientResponse } from '../models/Case/AssignClientResAndReq';
import{ CaseStatisticResponse } from '../models/Case/CasesStatisticRes';
import{ DeleteCaseResponse } from '../models/Case/DeleteCaseResAndReq';
@Injectable({
  providedIn: 'root'
})
// export class AdminService {

//   private http = inject(HttpClient);

//   private apiUrl =
//     `${environment.islamUrl}/case`;

//   getDashboard(): Observable<CasesDashboardComponent> {

//     return this.http.get<CasesDashboardComponent>(
//       `${this.apiUrl}/case-dashboard`
//     );

//   }

// }

export class CaseService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.BACK_API_URL}case`;
  private casePartyUrl = `${environment.BACK_API_URL}caseparty`;
  private caseAssignmentUrl = `${environment.BACK_API_URL}caseassignment`;

  getDashboard(
    pageNumber: number,
    pageSize: number,
    search?: string,
    status?: number
  ): Observable<DashboardResponse> {

    let params = new HttpParams()
      .set('PageNumber', pageNumber)
      .set('PageSize', pageSize);

    if (search) {
      params = params.set('Filter.Search', search);
    }

    if (status !== undefined) {
      params = params.set('Filter.Status', status);
    }

    return this.http.get<DashboardResponse>(
      `${this.apiUrl}/paginated`,
      { params }
    );
  }



  AddCase(payload: AddCaseRequest): Observable<AddCaseResponse> {
   let pay={...payload}
    pay.status=Number(payload.status);
    return this.http.post<AddCaseResponse>(
      `${this.apiUrl}/add`,
      pay
    );
  }


  AddCaseParty(payload: AddCasePartyRequest): Observable<AddCasePartyResponse> {
    return this.http.post<AddCasePartyResponse>(
      `${this.casePartyUrl}/add`,
      payload
    );
  }

  AssignLawyer(payload: AssignLawyerRequest): Observable<AssignLawyerResponse> {
    return this.http.post<AssignLawyerResponse>(
      `${this.caseAssignmentUrl}/assign-lawyer`,
      payload
    );
  }


    AssignClient(payload: AssignClientRequest): Observable<AssignClientResponse> {
    return this.http.post<AssignClientResponse>(
      `${this.caseAssignmentUrl}/assign-client`,
      payload
    );
  }


  GetCaseStatistics(caseId?: string): Observable<CaseStatisticResponse> {

    let params = new HttpParams();

    if (caseId) {
      params = params.set('lawyerId', caseId);
    }

    return this.http.get<CaseStatisticResponse>(
      `${this.apiUrl}/Statistic`
      
    );
  }


GetCasePartiesByCaseId(caseId: string): Observable<CasePartyListResponse> {
    return this.http.get<CasePartyListResponse>(
      `${this.casePartyUrl}/case/${caseId}`
    );
  }


  GetCaseById(caseId: string): Observable<CaseBasicResponse> {
    return this.http.get<CaseBasicResponse>(
      `${this.apiUrl}/get-by-id/${caseId}`
    );
  }

  GetCaseDetails(caseId: string): Observable<CaseDetailsResponse> {
    return this.http.get<CaseDetailsResponse>(
      `${this.apiUrl}/get-by-id/${caseId}/details`
    );
  }



  DeleteCase(caseId: string): Observable<DeleteCaseResponse> {
    return this.http.delete<DeleteCaseResponse>(
      `${this.apiUrl}/delete/${caseId}`
    );
  }


// inside CaseService, alongside AddCase
EditCase(payload: EditCaseRequest): Observable<EditCaseResponse> {
  return this.http.put<EditCaseResponse>(
    `${this.apiUrl}/edit`,
    payload
  );
}


}
import { EditCaseRequest,EditCaseResponse } from '../models/Case/EditCaseResAndReq';


export interface CaseBasic {
  id: string;
  number: string;
  title: string;
  description: string;
  type: string;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string | null;
  notes: string | null;
  clientName: string | null;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface CaseBasicResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CaseBasic;
}

export interface CasePartyDto {
  id?: string;
  name: string;
  role: string;
  // TODO: confirm actual fields once `parties` is populated with real data —
  // current sample response shows an empty array, so shape is unconfirmed.
}

export interface CaseClaimSummary {
  id?: string; // TODO: backend doesn't return this yet, but will in the future
  subject: string;
  facts: string;
  requests: string;
  amount: number;
}


export interface CaseDetails {
  id: string;
  number: string;
  title: string;
  description: string;
  type: string;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string | null;
  updatedAt: string | null;
  courtName: string | null;
  parties: CasePartyDto[]|null; // TODO: confirm real shape — currently only seen as null
  claim: CaseClaimSummary | null;       // TODO: confirm real shape — currently only seen as null
  nextSession: string | null; // TODO: confirm real shape — currently only seen as null
}

export interface CaseDetailsResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CaseDetails;
}

