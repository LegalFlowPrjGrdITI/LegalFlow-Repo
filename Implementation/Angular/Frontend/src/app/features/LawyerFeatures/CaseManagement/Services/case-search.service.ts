import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import { CaseSearchResult } from '../Models/CaseSearchResult';

@Injectable({
  providedIn: 'root',
})
export class CaseSearchService {
  private readonly baseUrl = environment.BACK_API_URL + 'AIAgentRAG';

  constructor(private http: HttpClient) {}

  /**
   * scoreThreshold = أقل درجة تشابه دلالي مقبولة.
   * 0.35 بدل 0.6 لأن نموذج text-embedding-3-small بيدي للنصوص العربية
   * المترابطة نطاق 0.30–0.60، فـ 0.6 كانت بتفلتر نتايج صحيحة.
   */
  searchCases(
    query: string,
    scoreThreshold: number = 0.35,
  ): Observable<Response<CaseSearchResult[]>> {
    const params = new HttpParams()
      .set('query', query)
      .set('scoreThreshold', scoreThreshold.toString());
    return this.http.get<Response<CaseSearchResult[]>>(`${this.baseUrl}/search`, { params });
  }

  /**
   * إعادة فهرسة كل قضايا ومستندات المحامي.
   * لازمة مرة واحدة للبيانات القديمة اللي اتعملت قبل تفعيل الفهرسة التلقائية.
   */
  reindex(): Observable<Response<string>> {
    return this.http.post<Response<string>>(`${this.baseUrl}/reindex`, {});
  }
}
