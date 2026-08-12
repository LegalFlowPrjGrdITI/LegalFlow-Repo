export interface NotificationModel {

  id: string;

  eventType: number;

  referenceType: number;

  referenceId?: string;

  title: string;

  body: string;

  isRead: boolean;

  createdAt: string;

}