import { Injectable, inject, signal } from '@angular/core';
import { NotificationModel } from '../models/notification.model';
import { NotificationService } from './notification.service';

/**
 * مخزن بسيط لعدد الإشعارات غير المقروءة.
 * بيتقرا من شريط الإجراءات السريعة (الجرس) وبيتحدّث من صفحة الإشعارات.
 */
@Injectable({ providedIn: 'root' })
export class UnreadNotificationsStore {
  private readonly notificationService = inject(NotificationService);

  private readonly _count = signal(0);

  /** عدد الإشعارات غير المقروءة */
  readonly count = this._count.asReadonly();

  /** يمنع أكتر من طلب في نفس الوقت */
  private isLoading = false;

  /** يجيب العدد من السيرفر (من غير سبينر عام) */
  refresh(): void {
    if (this.isLoading) {
      return;
    }

    this.isLoading = true;

    this.notificationService.getMyNotifications(true).subscribe({
      next: (res: any) => {
        const items: NotificationModel[] = res?.data ?? [];

        this._count.set(items.filter((item) => !item.isRead).length);

        this.isLoading = false;
      },

      error: () => {
        // فشل التحديث مش المفروض يكسر الشريط — بنسيب آخر عدد معروف
        this.isLoading = false;
      },
    });
  }

  /** تحديث فوري بعد ما إشعار (أو أكتر) يتقري */
  decrement(by = 1): void {
    this._count.update((current) => Math.max(0, current - by));
  }

  /** تصفير العدّاد */
  reset(): void {
    this._count.set(0);
  }
}
