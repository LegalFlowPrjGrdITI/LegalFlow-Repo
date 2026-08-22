import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner';
import { environment } from '../../../environments/environment';

export enum EventType {
  UploadDocument = 0, // Ensure enum values match backend numeric or string values
  SessionCreared = 1,
  SessionReminder = 2,
  CaseAssignmentRequest = 3,
  Create = 4,
}

@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.BACK_API_URL}Notification`;

  /**
   * @param silent لو true مش هيظهر السبينر العام — بيستخدمها عدّاد الجرس
   *               عشان التحديث في الخلفية ميقطعش الشاشة على المستخدم.
   */
  getMyNotifications(silent = false): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/mine`, {
      context: new HttpContext().set(SKIP_SPINNER, silent),
    });
  }

  markAsRead(id: string): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/mark-read/${id}`, {});
  }

  // --- API Methods per EventType ---

  handleUploadDocument(notificationId: string, targetId?: string): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/document/action`, { notificationId, targetId });
  }

  handleSessionCreated(notificationId: string, targetId?: string): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/session/created-action`, {
      notificationId,
      targetId,
    });
  }

  handleSessionReminder(notificationId: string, targetId?: string): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/session/reminder-action`, {
      notificationId,
      targetId,
    });
  }

  handleCaseAssignmentRequest(notificationId: string): Observable<any> {
    console.log("enter")
    return this.http.post<any>(`https://localhost:7081/api/V1/CaseAssignment/respond`, {
      assignmentId: notificationId,
      approve: true,
    });
  }

  handleCreate(notificationId: string, targetId?: string): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/create-action`, { notificationId, targetId });
  }
}
