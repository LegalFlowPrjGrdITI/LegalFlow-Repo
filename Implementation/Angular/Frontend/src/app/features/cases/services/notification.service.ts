import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export enum NotificationEventType {
  UploadDocument = 0,
  SessionCreated = 1,
  SessionReminder = 2,
  CaseAssignmentRequest = 3,
  Create = 4,
}

export enum NotificationReferenceType {
  Document = 0,
  Session = 1,
  CaseAssignment = 2,
  Case = 3,
}

export const NOTIFICATION_EVENT_TYPE_LABEL: Record<number, string> = {
  [NotificationEventType.UploadDocument]: 'رفع مستند',
  [NotificationEventType.SessionCreated]: 'جلسة جديدة',
  [NotificationEventType.SessionReminder]: 'تذكير بجلسة',
  [NotificationEventType.CaseAssignmentRequest]: 'طلب تعيين',
  [NotificationEventType.Create]: 'إشعار',
};

export interface NotificationDto {
  id: string;
  eventType: number;
  referenceType: number;
  referenceId: string | null;
  title: string;
  body: string;
  isRead: boolean;
  createdAt: string;
}

export interface NotificationListResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: NotificationDto[];
}

export interface MarkNotificationReadResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}

@Injectable({
  providedIn: 'root',
})
export class NotificationService {

  private http = inject(HttpClient);
  private notificationUrl = `${environment.BACK_API_URL}Notification`;

  GetMyNotifications(): Observable<NotificationListResponse> {
    return this.http.get<NotificationListResponse>(
      `${this.notificationUrl}/mine`,
    );
  }

  MarkAsRead(id: string): Observable<MarkNotificationReadResponse> {
    return this.http.put<MarkNotificationReadResponse>(
      `${this.notificationUrl}/mark-read/${id}`,
      {},
    );
  }
}
