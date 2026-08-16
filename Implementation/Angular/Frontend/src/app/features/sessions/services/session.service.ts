import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from './../../../environments/environment';
import { Observable } from 'rxjs';
import { AddSessionRequest } from '../models/session.model';

@Injectable({
  providedIn: 'root',
})
export class SessionService {
  private baseUrl = environment.BACK_API_URL + 'Session';

  constructor(private http: HttpClient) {}

  addSession(data: AddSessionRequest): Observable<any> {
   
    console.log("add : ",data)
   
    return this.http.post(`${this.baseUrl}/add`, data);
  }

  getByCaseId(caseId: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/case/${caseId}`);
  }

  getCases(): Observable<any> {
    return this.http.get(
      `${environment.BACK_API_URL}Case/lawyer/my-cases?pageNumber=1&pageSize=1000`,
    );
  }

  getCalendarSessions(): Observable<any> {
    return this.http.get(`${this.baseUrl}/calendar`);
  }

  getById(id: string): Observable<any> {
    return this.http.get(`${environment.BACK_API_URL}Session/get-by-id/${id}`);
  }
  editSession(data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/edit`, data);
  }
  sendSessionReminders(): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/send-reminders`, {});
  }
}
