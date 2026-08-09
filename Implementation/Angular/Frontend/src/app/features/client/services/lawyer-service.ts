import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { LawyerSearchParams } from '../models/lawyer-search-params';
import { PaginatedResult } from '../models/paginated-result';
import { LawyerSearch } from '../models/lawyer-search';
import { SpecializationDto } from '../models/specialization-dto';

@Injectable({
  providedIn: 'root'
})
export class LawyerService {

  private readonly baseUrl = 'https://localhost:7081/api/V1/Lawyer';

  private readonly specializationUrl =
    'https://localhost:7081/api/V1/Specialization';

  constructor(
    private readonly http: HttpClient
  ) {}

  getSearchableLawyers(
    params: LawyerSearchParams
  ): Observable<PaginatedResult<LawyerSearch>> {

    let httpParams = new HttpParams();

    if (params.search?.trim()) {
      httpParams = httpParams.set(
        'Search',
        params.search.trim()
      );
    }

    if (params.government) {
      httpParams = httpParams.set(
        'Government',
        params.government
      );
    }

    if (params.specializationId) {
      httpParams = httpParams.set(
        'SpecializationId',
        params.specializationId
      );
    }

    if (params.minExperience !== undefined) {
      httpParams = httpParams.set(
        'MinExperience',
        params.minExperience
      );
    }

    if (params.maxExperience !== undefined) {
      httpParams = httpParams.set(
        'MaxExperience',
        params.maxExperience
      );
    }

    if (params.minRate !== undefined) {
      httpParams = httpParams.set(
        'MinRate',
        params.minRate
      );
    }

    if (params.maxRate !== undefined) {
      httpParams = httpParams.set(
        'MaxRate',
        params.maxRate
      );
    }

    if (params.availability !== undefined) {
      httpParams = httpParams.set(
        'Availability',
        params.availability
      );
    }

    if (params.sortBy !== undefined) {
      httpParams = httpParams.set(
        'SortBy',
        params.sortBy
      );
    }

    httpParams = httpParams
      .set(
        'PageNumber',
        params.pageNumber ?? 1
      )
      .set(
        'PageSize',
        params.pageSize ?? 10
      );

    return this.http.get<PaginatedResult<LawyerSearch>>(
      `${this.baseUrl}/GetAllWithFilters`,
      {
        params: httpParams
      }
    );
  }

  getAll(): Observable<SpecializationDto[]> {

    return this.http.get<SpecializationDto[]>(
      `${this.specializationUrl}/GetAll`
    );
  }
}