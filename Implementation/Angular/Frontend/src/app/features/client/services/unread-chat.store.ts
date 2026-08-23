import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner';
import { environment } from '../../../environments/environment';
import { JwtService } from '../../auth/services/Decode.service';
import { ChatHubService } from './chat-hub';

/**
 * إجمالي الرسائل غير المقروءة في كل المحادثات.
 * بيتعرض كبادج جنب "المحادثات" في السايد بار للمحامي والعميل والعميل المؤقت.
 *
 * بيفضل شغال حتى لو المستخدم مش فاتح صفحة الشات، لأنه بيسمع على
 * نفس اتصال SignalR من غير ما يلغي اشتراك الصفحة.
 */
@Injectable({ providedIn: 'root' })
export class UnreadChatStore {
  private readonly http = inject(HttpClient);
  private readonly chatHub = inject(ChatHubService);
  private readonly jwt = inject(JwtService);

  private readonly baseUrl = `${environment.BACK_API_URL}ClientChat`;

  private readonly _count = signal(0);

  /** عدد الرسائل غير المقروءة */
  readonly count = this._count.asReadonly();

  private isLoading = false;
  private isInitialized = false;

  /**
   * بيتنادى مرة واحدة من السايد بار.
   * بيجيب العدد الحالي وبيفتح اتصال SignalR عشان يفضل محدَّث.
   */
  init(): void {
    if (this.isInitialized) {
      return;
    }

    this.isInitialized = true;

    this.refresh();

    this.chatHub
      .startConnection()
      .then(() => {
        // رسالة جديدة من طرف تاني -> زوّد العدّاد
        this.chatHub.subscribeToMessages((message) => {
          const myId = this.jwt.getUserId()?.toLowerCase();

          if (!myId || message.senderId?.toLowerCase() === myId) {
            return;
          }

          this._count.update((current) => current + 1);
        });

        // أي تغيير في قائمة المحادثات (قراءة/إرسال) -> اضبط العدّاد من السيرفر
        this.chatHub.subscribeToChatListUpdates(() => this.refresh());
      })
      .catch(() => {
        // فشل الاتصال مش المفروض يكسر السايد بار — العدّاد هيفضل على آخر قيمة
      });
  }

  /** يجيب العدد من السيرفر (من غير سبينر عام) */
  refresh(): void {
    if (this.isLoading) {
      return;
    }

    this.isLoading = true;

    this.http
      .get<{ data: number }>(`${this.baseUrl}/unread-count`, {
        context: new HttpContext().set(SKIP_SPINNER, true),
      })
      .subscribe({
        next: (res) => {
          this._count.set(res?.data ?? 0);
          this.isLoading = false;
        },

        error: () => {
          this.isLoading = false;
        },
      });
  }

  /** خصم فوري بعد ما رسائل محادثة تتقري */
  decrement(by: number): void {
    if (by <= 0) {
      return;
    }

    this._count.update((current) => Math.max(0, current - by));
  }

  reset(): void {
    this._count.set(0);
  }
}
