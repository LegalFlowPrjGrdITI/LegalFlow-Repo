import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map, startWith } from 'rxjs';
import { QuickActions } from '../../../../shared/components/quick-actions/quick-actions';
import { Sidebar } from '../../../../shared/components/sidebar/sidebar';

@Component({
  selector: 'app-client-layout',
  imports: [RouterOutlet, Sidebar, QuickActions],
  templateUrl: './client-layout.html',
  styleUrl: './client-layout.css',
  host: {
    '[class.full-height]': 'isFullHeightPage()',
  },
})
export class ClientLayout {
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
    this.currentUrl().startsWith('/client/client-ai-chat'),
  );

  /**
   * صفحة المحادثات بتتحكم في السكرول بنفسها، فبنمنع سكرول
   * منطقة المحتوى عشان الرسايل بس هي اللي تتحرك.
   */
  readonly isFullHeightPage = computed(() =>
    this.currentUrl().startsWith('/client/lawyer-chat'),
  );
}
