import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { NotificationModel } from '../../models/notification.model';
import { EventType, NotificationService } from '../../services/notification.service';
import { UnreadNotificationsStore } from '../../services/unread-notifications.store';
import { NotificationListComponent } from './../../components/notification-list/notification-list';

@Component({
  selector: 'app-notifications-page',
  standalone: true,
  imports: [CommonModule, FormsModule, NotificationListComponent],
  templateUrl: './notifications-page.html',
  styleUrl: './notifications-page.css',
})
export class NotificationsPageComponent implements OnInit {
  private readonly notificationService = inject(NotificationService);
  private readonly unreadStore = inject(UnreadNotificationsStore);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  notifications: NotificationModel[] = [];
  loading = false;
  activeFilter: 'all' | 'read' | 'unread' = 'all';
  selectedType: number | null = null;

  ngOnInit(): void {
    this.loadNotifications();
  }

  loadNotifications() {
    this.loading = true;

    this.notificationService.getMyNotifications().subscribe({
      next: (res: any) => {
        this.notifications = res.data ?? [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Notifications loading error', err);
        this.toast.show('فشل في تحميل الإشعارات', 'error');
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }

  get filteredNotifications(): NotificationModel[] {
    let result = [...this.notifications];

    if (this.activeFilter === 'read') {
      result = result.filter((n) => n.isRead);
    }

    if (this.activeFilter === 'unread') {
      result = result.filter((n) => !n.isRead);
    }

    if (this.selectedType !== null) {
      result = result.filter((n) => n.eventType === Number(this.selectedType));
    }

    return result;
  }

  markAllAsRead() {
    const unreadNotifications = this.filteredNotifications.filter((n) => !n.isRead);

    if (unreadNotifications.length === 0) {
      return;
    }

    unreadNotifications.forEach((notification) => {
      this.notificationService.markAsRead(notification.id).subscribe({
        next: () => {
          const item = this.notifications.find((n) => n.id === notification.id);
          if (item) {
            item.isRead = true;
          }
          this.unreadStore.decrement();
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Mark all read error', err);
          this.toast.show('تعذر تحديد جميع الإشعارات كمقروءة', 'error');
        },
      });
    });
  }

  markAsRead(id: string) {
    this.notificationService.markAsRead(id).subscribe({
      next: () => {
        const notification = this.notifications.find((n) => n.id === id);
        if (notification) {
          notification.isRead = true;
        }
        this.unreadStore.decrement();
        this.toast.show('تم تحديد الإشعار كمقروء', 'success');
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Mark read error', err);
        this.toast.show('فشل في تحديد الإشعار كمقروء', 'error');
      },
    });
  }

  doAction(notification: NotificationModel) {
    console.log('notification', notification);
    // Direct API execution & navigation
    this.processEventAction(notification);
  }

  private processEventAction(notification: NotificationModel) {
    const targetId = notification.referenceId;

    switch (notification.eventType) {
      case EventType.UploadDocument:
        this.router.navigate(['/lawyer/docLib/upload']);
        break;

      case EventType.SessionCreared:
        this.router.navigate(['/lawyer/sessions/add']);

        break;

      case EventType.SessionReminder:
        this.router.navigate(['/lawyer/sessions']);

        break;

      case EventType.CaseAssignmentRequest:
        this.notificationService.handleCaseAssignmentRequest(targetId!).subscribe({
          next: () => {
            this.toast.show('تم تنفيذ الإجراء بنجاح', 'success');
            this.router.navigate(['/lawyer/notifications', targetId]);
          },
          error: (err) => this.handleActionError(err),
        });
        break;

      case EventType.Create:
        this.router.navigate(['/lawyer/cases/add-case']);

        break;

      default:
        console.warn('Unhandled EventType:', notification.eventType);
        break;
    }
  }

  private handleActionError(err: any) {
    console.error('Action error:', err);
    this.toast.show('فشل في تنفيذ إجراء الإشعار', 'error');
  }
}
