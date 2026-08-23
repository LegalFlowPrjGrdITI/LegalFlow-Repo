import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map, startWith } from 'rxjs';
import { QuickActions } from '../quick-actions/quick-actions';
import { Sidebar } from '../sidebar/sidebar';

@Component({
  selector: 'app-dashboard-layout',
  standalone: true,
  imports: [RouterOutlet, Sidebar, QuickActions],
  templateUrl: './dashboard-layout.html',
  styleUrl: './dashboard-layout.css',
  host: {
    '[class.full-height]': 'isFullHeightPage()',
  },
})
export class DashboardLayout {
  private readonly router = inject(Router);

  private readonly currentUrl = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      map(() => this.router.url),
      startWith(this.router.url),
    ),
    { initialValue: this.router.url },
  );

  // صفحة شات الـ AI بتاخد ارتفاع الشاشة بالكامل، فبنخفي الشريط عليها
  readonly hideQuickActions = computed(() =>
    this.currentUrl().startsWith('/lawyer/lawyerChatAI'),
  );

  /**
   * صفحات بتتحكم في السكرول بنفسها (زي المحادثات).
   * من غير القفل ده الصفحة كلها بتـ scroll مع الرسايل بدل ما
   * السكرول يفضل جوه منطقة المحادثة بس.
   */
  readonly isFullHeightPage = computed(() =>
    this.currentUrl().startsWith('/lawyer/lawyer-chat'),
  );
}
