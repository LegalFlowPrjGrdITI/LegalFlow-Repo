import { HttpClient, HttpContext } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response';
import { ClientCaseDetails } from '../models/client-case-details';
import { ClientCasesResponse } from '../models/client-cases-response';
import { StartConversationResponse } from '../models/start-conversation-response';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner';

@Injectable({
  providedIn: 'root',
})
export class ClientService {
  private readonly http = inject(HttpClient);
  
  // Context مشترك لتخطي الـ Spinner
  private readonly skipSpinnerContext = new HttpContext().set(SKIP_SPINNER, true);

  // =========================================================
  // Get My Cases
  // =========================================================
  getMyCases(pageNumber: number = 1, pageSize: number = 5): Observable<ClientCasesResponse> {
    return this.http.get<ClientCasesResponse>(
      `${environment.BACK_API_URL}Case/client/my-cases?pageNumber=${pageNumber}&pageSize=${pageSize}`,
      { context: this.skipSpinnerContext }
    );
  }

  // =========================================================
  // Get Case Details
  // =========================================================
  getCaseDetails(caseId: string): Observable<ApiResponse<ClientCaseDetails>> {
    return this.http.get<ApiResponse<ClientCaseDetails>>(
      `${environment.BACK_API_URL}Case/client/details/${caseId}`,
      { context: this.skipSpinnerContext } // <-- تم إضافة SKIP_SPINNER
    );
  }

  // =========================================================
  // Start Conversation
  // =========================================================
  startConversation(lawyerId: string): Observable<ApiResponse<StartConversationResponse>> {
    return this.http.post<ApiResponse<StartConversationResponse>>(
      `${environment.BACK_API_URL}ClientChat/start-conversation`, // <-- تصحيح المسار من Case إلى ClientChat مباشرة
      { lawyerId },
      { context: this.skipSpinnerContext } // <-- تم إضافة SKIP_SPINNER
    );
  }
}