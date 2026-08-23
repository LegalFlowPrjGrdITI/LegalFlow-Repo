import { CommonModule } from '@angular/common';
import { Component, Input, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { JwtService } from '../../../features/auth/services/Decode.service';
import { MySubscriptionDetails } from '../../../features/LawyerFeatures/subscription/models/subscription.model';
import { SubscriptionService } from '../../../features/LawyerFeatures/subscription/services/subscription.service';

export type UsageKind = 'ai' | 'analysis';

/**
 * شريط بيوضح كام استخدام فاضل النهاردة للمستخدم.
 * بيتحط فوق صفحات الـ AI. بيتحدّث بنداء واحد على Subscription/me/details.
 */
@Component({
  selector: 'app-ai-usage-bar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ai-usage-bar.html',
  styleUrl: './ai-usage-bar.css',
})
export class AiUsageBar implements OnInit {
  /** 'ai' لمحادثات الذكاء الاصطناعي، 'analysis' لتحليل المستندات */
  @Input() kind: UsageKind = 'ai';

  private readonly subscriptionService = inject(SubscriptionService);
  private readonly router = inject(Router);
  private readonly jwt = inject(JwtService);

  readonly details = signal<MySubscriptionDetails | null>(null);
  readonly loaded = signal(false);

  readonly quota = computed(() => {
    const d = this.details();
    if (!d) return 0;
    return this.kind === 'ai' ? d.dailyAiQuota : d.dailyDocumentAnalysisQuota;
  });

  readonly used = computed(() => {
    const d = this.details();
    if (!d) return 0;
    return this.kind === 'ai' ? d.aiUsedToday : d.documentAnalysisUsedToday;
  });

  readonly remaining = computed(() => Math.max(0, this.quota() - this.used()));

  readonly percent = computed(() => {
    const q = this.quota();
    return q ? Math.min(100, Math.round((this.used() / q) * 100)) : 0;
  });

  readonly isExhausted = computed(
    () => this.loaded() && this.quota() > 0 && this.remaining() === 0,
  );

  readonly label = computed(() =>
    this.kind === 'ai' ? 'محادثات الذكاء الاصطناعي' : 'تحليل المستندات',
  );

  /** موعد التجديد بتوقيت المستخدم المحلي */
  readonly resetAt = computed(() => {
    const d = this.details();
    if (!d?.nextResetTimeUtc) return '';

    return new Date(d.nextResetTimeUtc).toLocaleString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
      day: 'numeric',
      month: 'long',
    });
  });

  ngOnInit(): void {
    this.refresh();
  }

  /** بينداها الأب بعد كل استخدام عشان العدّاد ينزل */
  refresh(): void {
    this.subscriptionService.getMyDetails(true).subscribe({
      next: (res) => {
        this.details.set(res.succeeded ? res.data : null);
        this.loaded.set(true);
      },
      error: () => {
        this.details.set(null);
        this.loaded.set(true);
      },
    });
  }

  goToSubscription(): void {
    const role = (this.jwt.getRole() ?? '').toLowerCase();

    this.router.navigate([
      role === 'client' || role === 'tempclient' ? '/client/subscription' : '/lawyer/subscription',
    ]);
  }
}
