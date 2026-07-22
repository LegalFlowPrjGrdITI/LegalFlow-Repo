import { Injectable, inject } from '@angular/core';

import { HttpClient, HttpParams } from '@angular/common/http';

import { Observable } from 'rxjs';

// import { environment } from '../environments/environment';
import { CasesDashboardComponent } from '../../features/cases/Components/CaseDashboard/cases-dashboard.component';
import { environment } from '../../environments/environment';
import { DashboardResponse } from '../models/Case/DashboardResp';
import { AddCaseRequest, AddCaseResponse } from '../models/Case/AddCaseReqAndRespone';
import{ AddCasePartyRequest, AddCasePartyResponse } from '../models/Case/AddCasePartyResAndReq';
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
      params = params.set('caseId', caseId);
    }

    return this.http.get<CaseStatisticResponse>(
      `${this.apiUrl}/Statistic`,
      { params }
    );
  }


  DeleteCase(caseId: string): Observable<DeleteCaseResponse> {
    return this.http.delete<DeleteCaseResponse>(
      `${this.apiUrl}/delete/${caseId}`
    );
  }


}
