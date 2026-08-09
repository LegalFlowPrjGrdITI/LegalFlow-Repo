import { CasesDashboardComponent } from './../../features/cases/cases/Components/CaseDashboard/cases-dashboard.component';
import { Injectable, inject } from '@angular/core';

import { HttpClient, HttpParams } from '@angular/common/http';

import { map, Observable } from 'rxjs';

// import { environment } from '../environments/environment';
import { environment } from '../../environments/environment';
import { DashboardResponse } from '../models/Case/DashboardResp';
import { AddCaseRequest, AddCaseResponse } from '../models/Case/AddCaseReqAndRespone';
import{ AddCasePartyRequest, AddCasePartyResponse, CasePartyListResponse, EditCasePartyRequest, EditCasePartyResponse, DeleteCasePartyResponse } from '../models/Case/AddCasePartyResAndReq';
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

    return this.http
      .get<LawyerCasesResponse>(`${this.apiUrl}/lawyer/my-cases`, { params })
      .pipe(
        map(res => ({
          data: res.data?.data ?? [],
          currentPage: res.data?.currentPage ?? 1,
          totalPages: res.data?.totalPages ?? 1,
          totalCount: res.data?.totalCount ?? 0,
          meta: res.data?.meta ?? null,
          pageSize: res.data?.pageSize ?? pageSize,
          hasPreviousPage: res.data?.hasPreviousPage ?? false,
          hasNextPage: res.data?.hasNextPage ?? false,
          messages: res.data?.messages ?? [],
          succeeded: res.succeeded ?? false
        }))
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

  GetAssignedClientsByCaseId(caseId: string): Observable<AssignedClientsResponse> {
    return this.http.get<AssignedClientsResponse>(
      `${this.caseAssignmentUrl}/clients/${caseId}`
    );
  }

  GetAssignedLawyersByCaseId(caseId: string): Observable<AssignedLawyersResponse> {
    return this.http.get<AssignedLawyersResponse>(
      `${this.caseAssignmentUrl}/lawyers/${caseId}`
    );
  }

  UnassignAssignment(assignmentId: string): Observable<UnassignAssignmentResponse> {
    return this.http.delete<UnassignAssignmentResponse>(
      `${this.caseAssignmentUrl}/delete/${assignmentId}`
    );
  }


  GetCaseStatistics(): Observable<CaseStatisticResponse> {

    return this.http.get<CaseStatisticResponse>(
      `${this.apiUrl}/lawyer/statistics`
    );
  }


GetCasePartiesByCaseId(caseId: string): Observable<CasePartyListResponse> {
    return this.http.get<CasePartyListResponse>(
      `${this.casePartyUrl}/case/${caseId}`
    );
  }

  EditCaseParty(payload: EditCasePartyRequest): Observable<EditCasePartyResponse> {
    return this.http.put<EditCasePartyResponse>(
      `${this.casePartyUrl}/edit`,
      payload
    );
  }

  DeleteCaseParty(id: string): Observable<DeleteCasePartyResponse> {
    return this.http.delete<DeleteCasePartyResponse>(
      `${this.casePartyUrl}/delete/${id}`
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

export interface SessionSummary {
  id: string;
  number: string;
  date: string; // DateOnly serialized as 'yyyy-MM-dd'
  startAt: string;
  notes: string | null;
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
  parties: CasePartyDto[];
  claim: CaseClaimSummary | null;
  nextSession: SessionSummary | null;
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

export interface AssignedClientResponse {
  assignmentId: string;
  clientId: string;
  clientName: string;
  clientEmail: string | null;
  clientPhone: string | null;
  status: number;
  approved: boolean;
  assignedAt: string;
}

export interface AssignedLawyerResponse {
  assignmentId: string;
  lawyerId: string;
  lawyerName: string;
  lawyerEmail: string | null;
  lawyerPhone: string | null;
  barNumber: string | null;
  officeName: string | null;
  status: number;
  approved: boolean;
  assignedAt: string;
}

export interface AssignedClientsResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: AssignedClientResponse[];
}

export interface AssignedLawyersResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: AssignedLawyerResponse[];
}

export interface UnassignAssignmentResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}

export interface LawyerCasesResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: DashboardResponse;
}

