// import { Injectable } from '@angular/core';

// @Injectable({
//   providedIn: 'root',
// })
// export class LawyerMangement {}


import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  UserStatus,
  LawyerResponse,
  Lawyer,
  ChangeStatusResponse,
  LawyerDetails,
  LawyerDocumentsResponse
} from '../models/lawyer.model';
// export interface Lawyer {
//   id: string;
//   name: string;
//   imageUrl: string | null;
//   government: string;
//   experienceYears: number;
//   rate: number;
//   reviewsCount: number;
//   status: number;
//   availability: boolean;
//   bio: string | null;
//   specializations: string[];
// }

// export interface LawyerResponse {
//   data: Lawyer[];
//   currentPage: number;
//   totalPages: number;
//   totalCount: number;
//   meta: unknown;
//   pageSize: number;
//   hasPreviousPage: boolean;
//   hasNextPage: boolean;
//   messages: string[];
//   succeeded: boolean;
// }

// export interface ChangeStatusResponse {
//   statusCode: number;
//   meta: unknown;
//   succeeded: boolean;
//   message: string;
//   errors: unknown;
//   errorsBag: unknown;
//   data: unknown;
// }

@Injectable({
  providedIn: 'root'
})
export class LawyerService {

  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.BACK_API_URL}Lawyer`;

  private readonly documentUrl = `${environment.BACK_API_URL}Document`;

  /**
   * Get lawyers with pagination and optional search.
   */
  getAllWithSearch(
    pageNumber: number = 1,
    pageSize: number = 10,
    search?: string
  ): Observable<LawyerResponse> {

    let params = new HttpParams()
      .set('PageNumber', pageNumber)
      .set('PageSize', pageSize);

    // Search is optional
    if (search?.trim()) {
      params = params.set('search', search.trim());
    }

    return this.http.get<LawyerResponse>(
      `${this.baseUrl}/GetAllWithSearch`,
      { params }
    );
  }

  /**
   * Change lawyer status.
   */
  // changeStatus(
  //   userId: string,
  //   status: number
  // ): Observable<ChangeStatusResponse> {

  //   const params = new HttpParams()
  //     .set('UserId', userId)
  //     .set('Status', status);

  //   return this.http.put<ChangeStatusResponse>(
  //     `${this.baseUrl}/ChangeStatus`,
  //     { params }
  //   );
  // }


  changeStatus(
  userId: string,
  status: number
): Observable<ChangeStatusResponse> {

  const params = new HttpParams()
    .set('UserId', userId)
    .set('Status', status.toString());

  return this.http.put<ChangeStatusResponse>(
    `${this.baseUrl}/ChangeStatus`,
    null,
    { params }
  );
}

  /**
   * Get lawyer details by id.
   */
  getById(id: string): Observable<LawyerDetails> {
    return this.http.get<LawyerDetails>(
      `${this.baseUrl}/GetById/${id}`
    );
  }

  /**
   * Get documents uploaded by a lawyer (admin view).
   */
  getLawyerDocuments(lawyerId: string): Observable<LawyerDocumentsResponse> {
    return this.http.get<LawyerDocumentsResponse>(
      `${this.documentUrl}/lawyer/${lawyerId}`
    );
  }

  /**
   * Soft delete a lawyer.
   */
  softDeleteUser(userId: string): Observable<ChangeStatusResponse> {
    return this.http.delete<ChangeStatusResponse>(
      `${this.baseUrl}/${userId}`
    );
  }

}