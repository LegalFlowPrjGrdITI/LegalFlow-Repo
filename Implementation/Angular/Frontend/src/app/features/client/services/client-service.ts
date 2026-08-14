import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response';
import { ClientCaseDetails } from '../models/client-case-details';
import { ClientCasesResponse } from '../models/client-cases-response';
import { StartConversationResponse } from '../models/start-conversation-response';

@Injectable({
  providedIn: 'root',
})
export class ClientService {
  private readonly http = inject(HttpClient);
  baseUrl = environment.BACK_API_URL + 'Case';
  getMyCases(pageNumber: number = 1, pageSize: number = 5): Observable<ClientCasesResponse> {
    return this.http.get<ClientCasesResponse>(
      `${this.baseUrl}/client/my-cases?pageNumber=${pageNumber}&pageSize=${pageSize}`,
    );
  }
  getCaseDetails(caseId: string): Observable<ApiResponse<ClientCaseDetails>> {
    return this.http.get<ApiResponse<ClientCaseDetails>>(
      `${this.baseUrl}/client/details/${caseId}`,
    );
  }
  startConversation(lawyerId: string): Observable<ApiResponse<StartConversationResponse>> {
    return this.http.post<ApiResponse<StartConversationResponse>>(
      `${this.baseUrl}/ClientChat/start-conversation`,
      {
        lawyerId,
      },
    );
  }
}
