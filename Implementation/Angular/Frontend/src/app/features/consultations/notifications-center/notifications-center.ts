import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

export interface AppNotification {
  id: string;
  title: string;
  message: string;
  consultationId: string;
  isRead: boolean;
  createdAt: string;
}

@Component({
  selector: 'app-notifications-center',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notifications-center.html',
  styleUrl: './notifications-center.css',
})
export class NotificationsCenter {
  private readonly _router = inject(Router);

  notifications = signal<AppNotification[]>([
    {
      id: '1',
      title: 'طلب استشارة جديد ',
      message: 'قام العميل أسامة بطلب استشارة قانونية فيديو كول',
      consultationId: 'c-101',
      isRead: false,
      createdAt: new Date().toISOString(),
    },
  ]);

  openNotification(item: AppNotification): void {
    item.isRead = true;
    this._router.navigate(['/consultations', item.consultationId]);
  }
}