import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ClientCasesResponse } from '../models/client-cases-response';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../models/api-response';
import { ClientCaseDetails } from '../models/client-case-details';
import { StartConversationResponse } from '../models/start-conversation-response';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ClientService {
  private readonly http = inject(HttpClient);

  getMyCases(pageNumber: number = 1, pageSize: number = 5): Observable<ClientCasesResponse> {
    return this.http.get<ClientCasesResponse>(
      ` ${environment.BACK_API_URL}Case/client/my-cases?pageNumber=${pageNumber}&pageSize=${pageSize}`,
    );
  }
  getCaseDetails(caseId: string): Observable<ApiResponse<ClientCaseDetails>> {
    return this.http.get<ApiResponse<ClientCaseDetails>>(
      `${environment.BACK_API}client/details/${caseId}`,
    );
  }
  startConversation(lawyerId: string): Observable<ApiResponse<StartConversationResponse>> {
    return this.http.post<ApiResponse<StartConversationResponse>>(
      ` ${environment.BACK_API_URL}ClientChat/start-conversation`,
      {
        lawyerId,
      },
    );
  }
}
