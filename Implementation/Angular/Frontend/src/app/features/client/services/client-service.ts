import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ClientCasesResponse } from '../models/client-cases-response';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../models/api-response';
import { ClientCaseDetails } from '../models/client-case-details';

@Injectable({
  providedIn: 'root',
})
export class ClientService {
  private readonly http = inject(HttpClient);

  getMyCases(pageNumber: number = 1, pageSize: number = 5): Observable<ClientCasesResponse> {
    return this.http.get<ClientCasesResponse>(
      `https://localhost:7081/api/V1/Case/client/my-cases?pageNumber=${pageNumber}&pageSize=${pageSize}`,
    );
  }
  getCaseDetails(caseId: string): Observable<ApiResponse<ClientCaseDetails>> {
    return this.http.get<ApiResponse<ClientCaseDetails>>(
      `https://localhost:7081/client/details/${caseId}`,
    );
  }
}
