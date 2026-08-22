import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideBell, lucideBotMessageSquare } from '@ng-icons/lucide';
import { filter } from 'rxjs';
import { JwtService } from '../../../features/auth/services/Decode.service';
import { UnreadNotificationsStore } from '../../../features/notifications/services/unread-notifications.store';

/**
 * شريط الإجراءات السريعة أعلى الصفحة (للمحامي والعميل).
 * اتنقل هنا من الـ sidebar: شات الـ AI + الإشعارات.
 * أيقونات بس من غير كلام، مع tooltip عند الـ hover.
 */
@Component({
  selector: 'app-quick-actions',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, NgIcon],
  providers: [
    provideIcons({
      lucideBell,
      lucideBotMessageSquare,
    }),
  ],
  templateUrl: './quick-actions.html',
  styleUrl: './quick-actions.css',
})
export class QuickActions implements OnInit {
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly unreadStore = inject(UnreadNotificationsStore);
  private readonly jwt = inject(JwtService);

  /** العميل المؤقت بيتعامل زي العميل العادي هنا */
  private readonly isClient = ['client', 'tempclient'].includes(
    (this.jwt.getRole() ?? '').toLowerCase(),
  );

  /** وجهة شات الـ AI حسب نوع المستخدم */
  readonly aiChatLink = this.isClient ? '/client/client-ai-chat' : '/lawyer/lawyerChatAI';

  readonly aiChatLabel = this.isClient ? 'المحامي الذكي' : 'المحامي AI';

  /** العميل مالوش صفحة إشعارات في التطبيق، فالجرس للمحامي بس */
  readonly showNotifications = !this.isClient;

  /** عدد الإشعارات غير المقروءة */
  readonly unreadCount = this.unreadStore.count;

  ngOnInit(): void {
    if (!this.showNotifications) {
      return;
    }

    this.unreadStore.refresh();

    // نحدّث العدّاد مع كل تنقل عشان يفضل متزامن
    this.router.events
      .pipe(
        filter((event) => event instanceof NavigationEnd),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(() => this.unreadStore.refresh());
  }

  /** 99+ بدل الأرقام الكبيرة */
  get badgeLabel(): string {
    const count = this.unreadCount();

    return count > 99 ? '99+' : String(count);
  }
}
