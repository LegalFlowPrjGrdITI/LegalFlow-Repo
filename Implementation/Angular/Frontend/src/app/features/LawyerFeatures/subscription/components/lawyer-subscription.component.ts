import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, signal } from '@angular/core';
import {
  Invoice,
  MySubscriptionDetails,
  SubscriptionPlan,
} from '../models/subscription.model';
import { SubscriptionService } from '../services/subscription.service';

@Component({
  selector: 'app-lawyer-subscription',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './lawyer-subscription.component.html',
  styleUrls: ['./lawyer-subscription.component.css'],
})
export class LawyerSubscriptionComponent implements OnInit {
  plans: SubscriptionPlan[] = [];
  details: MySubscriptionDetails | null = null;
  invoices: Invoice[] = [];

  isLoading = signal(false);
  loadingPlanId = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  constructor(
    private subscriptionService: SubscriptionService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.loadSubscriptionData();
  }

  loadSubscriptionData(): void {
    this.isLoading.set(true);

    // 1. تفاصيل الاشتراك + استهلاك النهاردة
    this.subscriptionService.getMyDetails().subscribe({
      next: (res) => {
        this.details = res.succeeded ? res.data : null;
        this.loadPlans();
      },
      error: () => {
        // مفيش اشتراك نشط — نكمل ونعرض الخطط عادي
        this.details = null;
        this.loadPlans();
      },
    });

    // 2. الفواتير الحقيقية
    this.subscriptionService.getInvoices().subscribe({
      next: (invoices) => {
        this.invoices = invoices;
        this.cdr.detectChanges();
      },
      error: () => {
        this.invoices = [];
        this.cdr.detectChanges();
      },
    });
  }

  private loadPlans(): void {
    this.subscriptionService.getPlans().subscribe({
      next: (plans) => {
        this.plans = plans.map((plan) => ({
          ...plan,
          period: 'شهرياً',
          features: [
            `${plan.dailyAiQuota} محادثة ذكاء اصطناعي يوميًا`,
            `${plan.dailyDocumentAnalysisQuota} تحليل مستند يوميًا`,
            plan.price > 0 ? 'أولوية في الدعم' : 'مناسبة للتجربة',
          ],
          isPopular: plan.price > 0,
          isCurrent: this.details?.planId === plan.id,
        }));

        this.isLoading.set(false);
        this.cdr.detectChanges();
      },
      error: () => {
        this.plans = [];
        this.isLoading.set(false);
        this.errorMessage.set('تعذر تحميل الخطط.');
        this.cdr.detectChanges();
      },
    });
  }

  choosePlan(plan: SubscriptionPlan): void {
    if (this.loadingPlanId() || plan.isCurrent) return;

    // الخطة المجانية مالهاش دفع
    if (plan.price <= 0) return;

    this.loadingPlanId.set(plan.id);
    this.errorMessage.set(null);

    this.subscriptionService.createCheckout(plan.id).subscribe({
      next: (res: any) => {
        const data = res.data ?? res;

        if (data?.checkoutUrl) {
          window.location.href = data.checkoutUrl;
          return;
        }

        this.errorMessage.set(res?.message ?? 'تعذر بدء عملية الدفع.');
        this.loadingPlanId.set(null);
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message ?? 'تعذر بدء عملية الدفع.');
        this.loadingPlanId.set(null);
        this.cdr.detectChanges();
      },
    });
  }

  /** نسبة الاستهلاك للشريط */
  resetLabel(): string {
    if (!this.details?.nextResetTimeUtc) return '';

    return new Date(this.details.nextResetTimeUtc).toLocaleString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
      day: 'numeric',
      month: 'long',
    });
  }

  usagePercent(used: number, quota: number): number {
    if (!quota) return 0;
    return Math.min(100, Math.round((used / quota) * 100));
  }
}
