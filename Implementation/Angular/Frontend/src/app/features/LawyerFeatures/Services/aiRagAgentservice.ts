import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult, Response } from '../../../core/models/Response/response-result';
import { environment } from '../../../environments/environment';
import { CaseDocumentResponse } from '../CaseManagement/Models/case-documents.model';

@Injectable({ providedIn: 'root' })
export class AIAgentRAGService {
  baseUrl = environment.BACK_API_URL + 'AIAgentRAG';
  private readonly _httpClient = inject(HttpClient);

  searchDocuments(
    queryText: string,
    pageIndex: number = 1,
    pageSize: number = 8,
  ): Observable<Response<PagedResult<CaseDocumentResponse>>> {
    // <-- إزالة المصفوفة []

    const params = new HttpParams()
      .set('queryText', queryText)
      .set('pageNumber', pageIndex.toString())
      .set('pageSize', pageSize.toString());

    return this._httpClient.get<Response<PagedResult<CaseDocumentResponse>>>(
      `${this.baseUrl}/search-documents`,
      { params },
    );
  }
}
