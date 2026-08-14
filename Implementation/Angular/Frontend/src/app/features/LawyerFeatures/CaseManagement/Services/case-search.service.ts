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

  searchCases(
    query: string,
    scoreThreshold: number = 0.6,
  ): Observable<Response<CaseSearchResult[]>> {
    const params = new HttpParams()
      .set('query', query)
      .set('scoreThreshold', scoreThreshold.toString());
    return this.http.get<Response<CaseSearchResult[]>>(`${this.baseUrl}/search`, { params });
  }
}
