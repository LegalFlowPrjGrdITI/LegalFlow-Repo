import { Injectable } from '@angular/core';
import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { LawyerSearchParams } from '../models/lawyer-search-params';
import { PaginatedResult } from '../models/paginated-result';
import { LawyerSearch } from '../models/lawyer-search';
import { SpecializationDto } from '../models/specialization-dto';
import { environment } from '../../../environments/environment';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner'; // <-- استيراد الـ Context Token

@Injectable({
  providedIn: 'root',
})
export class LawyerService {
  private readonly baseUrl = `${environment.BACK_API_URL}Lawyer`;
  private readonly specializationUrl = `${environment.BACK_API_URL}Specialization`;

  constructor(private readonly http: HttpClient) {}

  getSearchableLawyers(params: LawyerSearchParams): Observable<PaginatedResult<LawyerSearch>> {
    let httpParams = new HttpParams();

    if (params.search?.trim()) {
      httpParams = httpParams.set('Search', params.search.trim());
    }

    if (params.government) {
      httpParams = httpParams.set('Government', params.government);
    }

    if (params.specializationId) {
      httpParams = httpParams.set('SpecializationId', params.specializationId);
    }

    if (params.minExperience !== undefined) {
      httpParams = httpParams.set('MinExperience', params.minExperience);
    }

    if (params.maxExperience !== undefined) {
      httpParams = httpParams.set('MaxExperience', params.maxExperience);
    }

    if (params.minRate !== undefined) {
      httpParams = httpParams.set('MinRate', params.minRate);
    }

    if (params.maxRate !== undefined) {
      httpParams = httpParams.set('MaxRate', params.maxRate);
    }

    if (params.availability !== undefined) {
      httpParams = httpParams.set('Availability', params.availability);
    }

    if (params.sortBy !== undefined) {
      httpParams = httpParams.set('SortBy', params.sortBy);
    }

    httpParams = httpParams
      .set('PageNumber', params.pageNumber ?? 1)
      .set('PageSize', params.pageSize ?? 10);

    return this.http.get<PaginatedResult<LawyerSearch>>(`${this.baseUrl}/GetAllWithFilters`, {
      params: httpParams,
      context: new HttpContext().set(SKIP_SPINNER, true) // <-- تمرير خيار التخطي هنا
    });
  }

  getAll(): Observable<SpecializationDto[]> {
    return this.http.get<SpecializationDto[]>(`${this.specializationUrl}/GetAll`);
  }
}