import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AdminActivity } from '../models/admin-activity.model';

import { SKIP_SPINNER } from '../../../core/Context/skip-spinner';
import { environment } from '../../../environments/environment';
import { AdminStatistics } from '../models/admin-user.model';

@Injectable({
  providedIn: 'root',
})
export class AdminService {
  private apiUrl = `${environment.BACK_API_URL}Admin`;

  constructor(
    private http: HttpClient,
    private route: ActivatedRoute,
  ) {}

  getUsers(pageNumber: number, pageSize: number, search: string, role?: string, status?: string) {
    let params = new HttpParams().set('PageNumber', pageNumber).set('PageSize', pageSize);

    if (search) params = params.set('Search', search);

    if (role) params = params.set('Role', role);

    if (status) params = params.set('Status', status);

    return this.http.get<any>(`${this.apiUrl}/users`, {
      params,
      context: new HttpContext().set(SKIP_SPINNER, true),
    });
  }

  getStatistics() {
    return this.http.get<AdminStatistics>(`${this.apiUrl}/users/statistics`);
  }

  deleteUser(id: string) {
    return this.http.delete(`${this.apiUrl}/users/${id}`);
  }

  getUserById(id: string) {
    return this.http.get<any>(`${this.apiUrl}/users/${id}`);
  }

  updateUser(id: string, data: any) {
    return this.http.put(`${this.apiUrl}/users/${id}`, data);
  }

  getRecentActivities() {
    return this.http.get<AdminActivity[]>(`${this.apiUrl}/activity`);
  }
}
